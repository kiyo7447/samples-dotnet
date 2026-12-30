using System.Diagnostics;
using DiskQueue;

namespace GrpcGreeter.HostedServices;

/// <summary>たまったメッセージを、まとめてファイルのキューへ書く。</summary>
public class PersistentQueueHostedService(
	MessageBuffer buffer,
	IConfiguration configuration,
	ILogger<PersistentQueueHostedService> logger) : BackgroundService
{
	// 停止するときの書き込みを試す回数。ホストの停止期限（既定は30秒）に収まるようにする。
	private const int FinalAttempts = 4;

	private readonly string queuePath = QueuePath.Resolve(configuration["QueuePath"]);

	// 取り出したが、まだ書き込めていないメッセージ。順番を保つため、バッファーには戻さない。
	private readonly List<MessageBuffer.Item> pending = [];

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		logger.LogInformation("永続化を開始します。QueuePath={QueuePath}", queuePath);

		// 書き込んでいる間に届いたメッセージは、次の回にまとめて書き込む。
		try
		{
			while (true)
			{
				await buffer.WaitAsync(stoppingToken);
				while (!Persist())
				{
					await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
				}
			}
		}
		catch (OperationCanceledException)
		{
			// 停止の要求
		}

		// 停止する前に、残りのメッセージを書き出す。
		// Webサーバーはこのサービスより先に停止するため、ここで新しいメッセージは増えない。
		// 書き込めなかったメッセージの送信元には、成功の応答を返していない。
		for (var attempt = 1; !Persist(); attempt++)
		{
			if (attempt == FinalAttempts)
			{
				logger.LogCritical("書き込めなかったメッセージを残して停止します。件数={Count}", pending.Count);
				return;
			}
			await Task.Delay(TimeSpan.FromSeconds(1), CancellationToken.None);
		}
	}

	/// <summary>たまっているメッセージを書き込む。失敗したときはfalseを返し、次に同じメッセージからやり直す。</summary>
	private bool Persist()
	{
		// 前回の残りがあれば、先に書き込む。
		if (!WritePending())
		{
			return false;
		}
		pending.AddRange(buffer.TakeAll());
		return WritePending();
	}

	private bool WritePending()
	{
		if (pending.Count == 0)
		{
			return true;
		}

		var start = Stopwatch.GetTimestamp();
		int byteCount;
		try
		{
			byteCount = Write(pending.ConvertAll(item => item.Message));
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "データの永続化に失敗しました。後で再試行します。件数={Count}", pending.Count);
			return false;
		}

		logger.LogInformation("データの永続化, 処理メッセージ数={Count:N0}, データ量={Bytes:N0}byte, 処理時間={Elapsed:N0}ms",
			pending.Count, byteCount, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
		buffer.Complete(pending);
		pending.Clear();
		return true;
	}

	/// <summary>メッセージをまとめてキューへ書き、書いたバイト数を返す。途中で失敗したときは、1件も書かない。</summary>
	protected virtual int Write(IReadOnlyList<byte[]> messages)
	{
		var byteCount = 0;
		using var queue = PersistentQueue.WaitFor(queuePath, TimeSpan.FromSeconds(5));
		using var session = queue.OpenSession();
		foreach (var message in messages)
		{
			byteCount += message.Length;
			session.Enqueue(message);
		}
		session.Flush();
		return byteCount;
	}
}
