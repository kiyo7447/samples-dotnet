using System.Diagnostics;
using System.Text;
using DiskQueue;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DequeueClientConsoleApp;

/// <summary>ファイルのキューから、一定の間隔でメッセージをまとめて取り出す。</summary>
public class DequeueQueueHostedService(
	IOptions<AppSettings> options,
	ILogger<DequeueQueueHostedService> logger) : BackgroundService
{
	private readonly AppSettings settings = options.Value;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		var queuePath = QueuePath.Resolve(settings.QueuePath);
		logger.LogInformation("取り出しを開始します。QueuePath={QueuePath}", queuePath);

		using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.DoWorkTimeSpan));
		try
		{
			do
			{
				try
				{
					DequeueAll(queuePath);
				}
				catch (Exception ex)
				{
					// キューが使用中だったときなど。次の周期でやり直す。
					logger.LogWarning(ex, "取り出しに失敗しました。次の周期で再試行します。");
				}
			}
			while (await timer.WaitForNextTickAsync(stoppingToken));
		}
		catch (OperationCanceledException)
		{
			// 停止の要求
		}
	}

	private void DequeueAll(string queuePath)
	{
		using var queue = PersistentQueue.WaitFor(queuePath, TimeSpan.FromSeconds(settings.QueueAccessTimeout));
		using var session = queue.OpenSession();

		var start = Stopwatch.GetTimestamp();
		var count = 0;
		var byteCount = 0;
		while (session.Dequeue() is { } data)
		{
			count++;
			byteCount += data.Length;
			logger.LogDebug("{Message}, count={Count}", Encoding.UTF8.GetString(data), count);
		}

		if (count > 0)
		{
			// Flushするまで、取り出したことは確定しない。
			session.Flush();
			logger.LogInformation("一括Dequeue処理, 処理メッセージ数={Count:N0}, データ量={Bytes:N0}byte, 処理時間={Elapsed:N0}ms",
				count, byteCount, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
		}
	}
}
