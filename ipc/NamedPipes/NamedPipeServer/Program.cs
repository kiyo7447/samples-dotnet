using System.IO.Pipes;

// サーバーからクライアントへの一方向の通信
await using var pipeServer = new NamedPipeServerStream("testpipe", PipeDirection.Out);

Console.WriteLine("NamedPipeServer がクライアントの接続を待っています...");
await pipeServer.WaitForConnectionAsync();
Console.WriteLine("クライアントが接続しました。");

await using (var writer = new StreamWriter(pipeServer))
{
    await writer.WriteLineAsync("Hello, Named Pipe");
}

Console.WriteLine("サーバーが終了しました。");
