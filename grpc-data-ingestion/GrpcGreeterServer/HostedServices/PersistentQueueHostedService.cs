using System.Diagnostics;
using System.Text;
using DiskQueue;

namespace GrpcGreeter.HostedServices;

/// <summary>たまったメッセージを、一定の間隔でまとめてファイルのキューへ書く。</summary>
public class PersistentQueueHostedService(
	MessageBuffer buffer,
	IConfiguration configuration,
	ILogger<PersistentQueueHostedService> logger) : BackgroundService
{
	private readonly string queuePath = QueuePath.Resolve(configuration["QueuePath"]);

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		logger.LogInformation("永続化を開始します。QueuePath={QueuePath}", queuePath);

		// PeriodicTimerは前回の処理が終わるまで次を始めないため、処理が重ならない。
		using var timer = new PeriodicTimer(TimeSpan.FromSeconds(3));
		try
		{
			while (await timer.WaitForNextTickAsync(stoppingToken))
			{
				Persist();
			}
		}
		catch (OperationCanceledException)
		{
			// 停止の要求
		}
	}

	public override async Task StopAsync(CancellationToken cancellationToken)
	{
		await base.StopAsync(cancellationToken);
		// 停止する前に、残りのメッセージを書き出す。
		Persist();
	}

	private void Persist()
	{
		var messages = buffer.TakeAll();
		if (messages.Count == 0)
		{
			return;
		}

		var start = Stopwatch.GetTimestamp();
		var byteCount = 0;
		try
		{
			using var queue = PersistentQueue.WaitFor(queuePath, TimeSpan.FromSeconds(30));
			using var session = queue.OpenSession();
			foreach (var message in messages)
			{
				var data = Encoding.UTF8.GetBytes(message);
				byteCount += data.Length;
				session.Enqueue(data);
			}
			session.Flush();
		}
		catch (Exception ex)
		{
			// 書き込めなかったメッセージは戻して、次の周期でやり直す。
			messages.ForEach(buffer.Add);
			logger.LogError(ex, "データの永続化に失敗しました。次の周期で再試行します。件数={Count}", messages.Count);
			return;
		}

		logger.LogInformation("データの永続化, 処理メッセージ数={Count:N0}, データ量={Bytes:N0}byte, 処理時間={Elapsed:N0}ms",
			messages.Count, byteCount, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
	}
}
