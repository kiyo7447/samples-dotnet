using System;
using System.Net.Http;
using System.Threading.Tasks;
using Grpc.Net.Client;
using GrpcGreeter;

namespace GrpcClinetConsoleAppLegacy
{
	/// <summary>
	/// .NET Framework 4.8からgRPCを呼び出す。
	/// 標準のHttpClientはHTTP/2に対応しないため、WinHttpHandlerを使う。
	/// Windows 11またはWindows Server 2022以降と、HTTPSの接続先が必要。
	/// </summary>
	class Program
	{
		static async Task Main(string[] args)
		{
			var address = args.Length > 0 ? args[0] : "https://localhost:5001";

			using (var channel = GrpcChannel.ForAddress(address, new GrpcChannelOptions { HttpHandler = new WinHttpHandler() }))
			{
				var client = new Greeter.GreeterClient(channel);
				var reply = await client.SayHelloAsync(
					new HelloRequest { Name = ".NET Framework 4.8" },
					deadline: DateTime.UtcNow.AddSeconds(10));
				Console.WriteLine(reply.Message);
			}
		}
	}
}
