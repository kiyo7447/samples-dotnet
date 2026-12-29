using Grpc.Core;

namespace GrpcGreeter;

public class GreeterService(MessageBuffer buffer) : Greeter.GreeterBase
{
	public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
	{
		var message = $"Hello {request.Name} sv time:{DateTime.Now:HH:mm:ss.FFF}";

		// ここでファイルに書くと、1回の処理が7～8msから70～90msに延びる。
		// メモリーにためるだけにして、PersistentQueueHostedServiceがまとめて永続化する。
		// 注意: 応答を返した後、永続化する前にプロセスが異常終了すると、そのメッセージは失われる。
		buffer.Add(message);

		return Task.FromResult(new HelloReply { Message = message });
	}
}
