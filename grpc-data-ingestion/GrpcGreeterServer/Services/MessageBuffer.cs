using System.Threading.Channels;

namespace GrpcGreeter;

/// <summary>受信したメッセージを、ファイルへ書くまで一時的にためる。</summary>
/// <param name="capacity">ためられる件数。永続化が遅れても、メモリーを使い切らないようにする。</param>
public class MessageBuffer(int capacity = 30_000)
{
	private readonly Channel<string> channel = Channel.CreateBounded<string>(
		new BoundedChannelOptions(capacity) { SingleReader = true, FullMode = BoundedChannelFullMode.Wait });

	/// <summary>メッセージを追加する。いっぱいのときは、空くまで待つ。</summary>
	public ValueTask AddAsync(string message, CancellationToken cancellationToken = default) =>
		channel.Writer.WriteAsync(message, cancellationToken);

	/// <summary>たまっているメッセージを取り出す。一度に取り出すのは、最大でcapacity件。</summary>
	public List<string> TakeAll()
	{
		var messages = new List<string>();
		while (messages.Count < capacity && channel.Reader.TryRead(out var message))
		{
			messages.Add(message);
		}
		return messages;
	}
}
