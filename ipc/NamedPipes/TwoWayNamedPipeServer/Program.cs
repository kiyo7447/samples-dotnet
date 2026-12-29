using System.Globalization;
using System.IO.Pipes;
using System.Text;

// リダイレクトしたときも日本語が化けないように、入出力をUTF-8にする。
Console.OutputEncoding = Encoding.UTF8;

// 双方向の通信。一方向のサンプルと混ざらないように、パイプの名前を分ける。
await using var pipeServer = new NamedPipeServerStream("testpipe-twoway", PipeDirection.InOut);

Console.WriteLine("NamedPipeServer がクライアントの接続を待っています...");
await pipeServer.WaitForConnectionAsync();
Console.WriteLine("クライアントが接続しました。");

using var reader = new StreamReader(pipeServer, leaveOpen: true);
await using var writer = new StreamWriter(pipeServer, leaveOpen: true) { AutoFlush = true };

// クライアントが切断すると、ReadLineAsyncはnullを返す。
while (await reader.ReadLineAsync() is { } message)
{
    Console.WriteLine($"クライアントから受信: {message}");

    // 受け取ったメッセージを逆順にして返す。絵文字などは複数のcharでできているため、見た目の1文字ごとに分ける。
    var reversed = string.Concat(StringInfo.ParseCombiningCharacters(message).Reverse()
        .Select(index => StringInfo.GetNextTextElement(message, index)));
    await writer.WriteLineAsync($"サーバーからの応答: {reversed}");

    if (message == "終了")
    {
        break;
    }
}

Console.WriteLine("サーバーが終了しました。");
