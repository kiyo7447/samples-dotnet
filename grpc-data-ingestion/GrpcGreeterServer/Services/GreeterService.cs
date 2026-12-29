using Grpc.Core;

namespace GrpcGreeter;

public class GreeterService(MessageBuffer buffer) : Greeter.GreeterBase
{
	public override async Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
	{
		var message = $"Hello {request.Name} sv time:{DateTime.Now:HH:mm:ss.FFF}";

		// ここでファイルに書くと、1回の処理が7～8msから70～90msに延びる。
		// メモリーにためるだけにして、PersistentQueueHostedServiceがまとめて永続化する。
		// 注意: 応答を返した後、永続化する前にプロセスが異常終了すると、そのメッセージは失われる。
		// バッファーがいっぱいのときは、空くまで応答を待たせる。
		await buffer.AddAsync(message, context.CancellationToken);

		return new HelloReply { Message = message };
	}
}
