using System.Threading.Channels;

namespace GrpcGreeter;

/// <summary>受信したメッセージを、ファイルへ書くまで一時的にためる。</summary>
/// <param name="capacity">書き込みが終わっていないメッセージの上限。取り出した後も、書き込みが終わるまで数える。</param>
/// <remarks>メモリーの使用量の上限は、capacity×1件の上限（Program.csのMaxReceiveMessageSize）で決まる。</remarks>
public class MessageBuffer(int capacity = 2_000)
{
	private readonly Channel<Item> channel = Channel.CreateUnbounded<Item>(new UnboundedChannelOptions { SingleReader = true });
	private readonly SemaphoreSlim slots = new(capacity, capacity);

	/// <summary>メッセージを追加し、ファイルへの書き込みが終わるまで待つ。いっぱいのときは、空くまで待つ。</summary>
	/// <remarks>待つのを途中でやめても、追加したメッセージは後で書き込まれることがある。</remarks>
	public async Task AddAsync(byte[] message, CancellationToken cancellationToken = default)
	{
		await slots.WaitAsync(cancellationToken);
		var item = new Item(message);
		channel.Writer.TryWrite(item);
		await item.Persisted.WaitAsync(cancellationToken);
	}

	/// <summary>メッセージが届くまで待つ。</summary>
	public async Task WaitAsync(CancellationToken cancellationToken) => await channel.Reader.WaitToReadAsync(cancellationToken);

	/// <summary>たまっているメッセージを取り出す。書き込みが終わったら、Completeを呼ぶ。</summary>
	public List<Item> TakeAll()
	{
		var items = new List<Item>();
		while (channel.Reader.TryRead(out var item))
		{
			items.Add(item);
		}
		return items;
	}

	/// <summary>書き込みが終わったことを、AddAsyncで待っている呼び出し元へ伝える。</summary>
	public void Complete(IReadOnlyCollection<Item> items)
	{
		if (items.Count == 0)
		{
			return;
		}
		slots.Release(items.Count);
		foreach (var item in items)
		{
			item.SetPersisted();
		}
	}

	public class Item(byte[] message)
	{
		private readonly TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);

		public byte[] Message => message;

		internal Task Persisted => completion.Task;

		internal void SetPersisted() => completion.TrySetResult();
	}
}
