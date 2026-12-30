using System.Text;
using Grpc.Core;

namespace GrpcGreeter;

public class GreeterService(MessageBuffer buffer) : Greeter.GreeterBase
{
	public override async Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
	{
		var message = $"Hello {request.Name} sv time:{DateTime.Now:HH:mm:ss.FFF}";

		// 1件ずつファイルに書くと、1回の処理が7～8msから70～90msに延びる。
		// そのため、同時に届いたメッセージをPersistentQueueHostedServiceがまとめて書き込む。
		// 書き込みが終わってから応答するので、成功の応答を受け取ったメッセージは、サーバーが停止しても失われない。
		// 応答がないときやエラーのときは、書き込まれたかどうかが分からない。再送すると、同じメッセージが2件になることがある。
		await buffer.AddAsync(Encoding.UTF8.GetBytes(message), context.CancellationToken);

		return new HelloReply { Message = message };
	}
}
