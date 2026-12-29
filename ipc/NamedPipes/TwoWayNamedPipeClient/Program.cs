using System.IO.Pipes;
using System.Text;

// 日本語を正しく読み書きするために、入出力をUTF-8にする。
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

await using var pipeClient = new NamedPipeClientStream(".", "testpipe-twoway", PipeDirection.InOut, PipeOptions.Asynchronous);

Console.WriteLine("サーバーに接続中...");
await pipeClient.ConnectAsync(10_000);

using var reader = new StreamReader(pipeClient, leaveOpen: true);
await using var writer = new StreamWriter(pipeClient, leaveOpen: true) { AutoFlush = true };

while (true)
{
    Console.Write("サーバーに送るメッセージを入力してください（「終了」で終わる）: ");
    // 入力が終わったとき（Ctrl+Z）も終了する。
    var message = Console.ReadLine() ?? "終了";
    await writer.WriteLineAsync(message);

    var response = await reader.ReadLineAsync();
    if (response is null)
    {
        Console.WriteLine("サーバーが切断しました。");
        break;
    }
    Console.WriteLine($"サーバーから受信: {response}");

    if (message == "終了")
    {
        break;
    }
}

Console.WriteLine("クライアントが終了しました。");
