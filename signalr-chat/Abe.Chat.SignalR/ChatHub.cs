using Microsoft.AspNetCore.SignalR;

namespace Abe.Chat;

/// <summary>受け取ったメッセージに通し番号を付けて、すべてのクライアントへ送る。</summary>
public class ChatHub : Hub
{
    // ハブのインスタンスは呼び出しごとに作られるため、番号は静的フィールドで共有する。
    private static int counter;

    public Task SendAll(string text)
    {
        MessageRules.Validate(text);
        return Clients.All.SendAsync("Receive", $"{Interlocked.Increment(ref counter)}:{text}");
    }
}

/// <summary>複数の値を受け取り、複数の値を送る例</summary>
public class ChatHub2 : Hub
{
    private static int counter;

    public Task SendAll(string text, int num)
    {
        MessageRules.Validate(text);
        return Clients.All.SendAsync("Receive", $"{Interlocked.Increment(ref counter)}:{text}*{num}", "hogehoge");
    }
}

/// <summary>受け取ったメッセージを、そのまま送る。</summary>
public class EchoHub : Hub
{
    public Task Send(string text)
    {
        MessageRules.Validate(text);
        return Clients.All.SendAsync("Receive", text);
    }
}

internal static class MessageRules
{
    /// <summary>1件の文字数の上限。画面の入力欄（index.htmlのmaxlength）と合わせる。</summary>
    private const int MaxLength = 1000;

    // SignalRの受信の上限（既定は32KB）を超えると、エラーを返さずに接続が切れる。その前に、理由の分かるエラーを返す。
    public static void Validate(string? text)
    {
        if (text is null || text.Length > MaxLength)
        {
            throw new HubException($"メッセージは{MaxLength}文字以内で入力してください。");
        }
    }
}
