using System.Diagnostics;
using Grpc.Core;
using Grpc.Net.Client;
using GrpcGreeter;

// 使い方: GrpcClinetConsoleApp [接続先] [繰り返し回数]
// 回数を省略すると、Ctrl+Cで止めるまで送り続ける。
var address = args.ElementAtOrDefault(0) ?? "https://localhost:5001";
var repeat = args.Length > 1 ? int.Parse(args[1]) : int.MaxValue;

const int MessageCount = 100;
// 1メッセージを約12KBにする。
var padding = new string('a', 12100);
var clientId = Environment.ProcessId % 1000;

// チャネルは作り直さず、使い回す。
using var channel = GrpcChannel.ForAddress(address);
var client = new Greeter.GreeterClient(channel);

for (var i = 0; i < repeat; i++)
{
	if (i > 0)
	{
		var sleep = Random.Shared.Next(100, 5000);
		Console.WriteLine($"Sleep({sleep})");
		await Task.Delay(sleep);
	}

	var start = Stopwatch.GetTimestamp();
	var header = $"World 端末ID:{clientId:D3}, クライアント送信時間:{DateTime.Now:HH:mm:ss.FFF}";
	try
	{
		// サーバーは、ファイルに書き込んでから応答する。同時に送ると、サーバーがまとめて書き込める。
		await Task.WhenAll(Enumerable.Range(0, MessageCount).Select(_ => client.SayHelloAsync(
			new HelloRequest { Name = header + padding },
			deadline: DateTime.UtcNow.AddSeconds(10)).ResponseAsync));
		Console.WriteLine($"メッセージヘッダー={header}, {MessageCount}件の送信時間={Stopwatch.GetElapsedTime(start).TotalMilliseconds:N0}ms");
	}
	catch (RpcException ex)
	{
		Console.Error.WriteLine($"メッセージの送信でエラーが発生しました。{ex.Status}, 処理時間={Stopwatch.GetElapsedTime(start).TotalMilliseconds:N0}ms");
		return 1;
	}
}

return 0;
