using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace GreetService
{
	/// <summary>
	/// SayHelloは、自分自身のHelloer.SayHelloとGreeter.SayHello2をgRPCで順に呼び出す。
	/// クライアントはStartupで登録し、チャネルを使い回す。
	/// </summary>
	public class GreeterService : Greeter.GreeterBase
	{
		private readonly ILogger<GreeterService> _logger;
		private readonly HelloService.Helloer.HelloerClient _helloerClient;
		private readonly Greeter.GreeterClient _greeterClient;

		public GreeterService(
			ILogger<GreeterService> logger,
			HelloService.Helloer.HelloerClient helloerClient,
			Greeter.GreeterClient greeterClient)
		{
			_logger = logger;
			_helloerClient = helloerClient;
			_greeterClient = greeterClient;
		}

		public override Task<HelloReply> SayHello2(HelloRequest request, ServerCallContext context)
		{
			_logger.LogInformation("SayHello2 Headers.Count:{Count}", context.GetHttpContext().Request.Headers.Count);

			return Task.FromResult(new HelloReply
			{
				ResultStatus = ResultStatus.Ok,
				Hello = new Hello { Message = "Greeter.SayHello2:" + request.Name }
			});
		}

		public override async Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
		{
			_logger.LogInformation("SayHello Headers.Count:{Count}", context.GetHttpContext().Request.Headers.Count);

			// 呼び出し元のキャンセルと期限を、内側の呼び出しにも伝える。
			var hello = await _helloerClient.SayHelloAsync(
				new HelloService.HelloRequest { Name = request.Name },
				deadline: context.Deadline,
				cancellationToken: context.CancellationToken);

			var hello2 = await _greeterClient.SayHello2Async(
				new HelloRequest { Name = hello.Hello.Message },
				deadline: context.Deadline,
				cancellationToken: context.CancellationToken);

			return new HelloReply
			{
				ResultStatus = ResultStatus.Ok,
				Hello = new Hello { Message = "Greeter.SayHello:" + hello2.Hello.Message }
			};
		}
	}
}
