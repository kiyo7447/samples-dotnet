using System.Threading.Channels;

namespace GrpcGreeter;

/// <summary>受信したメッセージを、ファイルへ書くまで一時的にためる。</summary>
public class MessageBuffer
{
	private readonly Channel<string> channel = Channel.CreateUnbounded<string>(new UnboundedChannelOptions { SingleReader = true });

	public void Add(string message) => channel.Writer.TryWrite(message);

	/// <summary>たまっているメッセージをすべて取り出す。</summary>
	public List<string> TakeAll()
	{
		var messages = new List<string>();
		while (channel.Reader.TryRead(out var message))
		{
			messages.Add(message);
		}
		return messages;
	}
}
