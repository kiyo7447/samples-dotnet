using System.IO.Pipes;

await using var pipeClient = new NamedPipeClientStream(".", "testpipe", PipeDirection.In);

Console.WriteLine("サーバーに接続中...");
await pipeClient.ConnectAsync(10_000);

using var reader = new StreamReader(pipeClient);
while (await reader.ReadLineAsync() is { } line)
{
    Console.WriteLine($"受信: {line}");
}

Console.WriteLine("クライアントが終了しました。");
