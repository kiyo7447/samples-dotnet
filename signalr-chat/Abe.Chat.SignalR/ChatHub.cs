using Microsoft.AspNetCore.SignalR;

namespace Abe.Chat;

/// <summary>受け取ったメッセージに通し番号を付けて、すべてのクライアントへ送る。</summary>
public class ChatHub : Hub
{
    // ハブのインスタンスは呼び出しごとに作られるため、番号は静的フィールドで共有する。
    private static int counter;

    public Task SendAll(string text) =>
        Clients.All.SendAsync("Receive", $"{Interlocked.Increment(ref counter)}:{text}");
}

/// <summary>複数の値を受け取り、複数の値を送る例</summary>
public class ChatHub2 : Hub
{
    private static int counter;

    public Task SendAll(string text, int num) =>
        Clients.All.SendAsync("Receive", $"{Interlocked.Increment(ref counter)}:{text}*{num}", "hogehoge");
}

/// <summary>受け取ったメッセージを、そのまま送る。</summary>
public class EchoHub : Hub
{
    public Task Send(string text) => Clients.All.SendAsync("Receive", text);
}
