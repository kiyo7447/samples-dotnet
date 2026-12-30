using System.Threading.Channels;
using Abe.Chat;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;

namespace SamplesDotnet.Tests;

/// <summary>signalr-chatのハブ</summary>
[TestClass]
public class SignalRChatTests
{
    private static WebApplicationFactory<ChatHub> factory = null!;

    [ClassInitialize]
    public static void Start(TestContext _) => factory = new WebApplicationFactory<ChatHub>();

    [ClassCleanup]
    public static void Stop() => factory.Dispose();

    private static HubConnection Connect(string path) => new HubConnectionBuilder()
        .WithUrl(new Uri(factory.Server.BaseAddress, path), options =>
        {
            options.Transports = HttpTransportType.LongPolling;
            options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
        })
        .Build();

    [TestMethod]
    [DataRow("/")]
    [DataRow("/chat.js")]
    [DataRow("/lib/signalr/signalr.min.js")]
    public async Task 画面のファイルを配信する(string path)
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(path);

        Assert.IsTrue(response.IsSuccessStatusCode, $"{path}: {response.StatusCode}");
    }

    [TestMethod]
    public async Task 送信したメッセージが全員に番号付きで届く()
    {
        await using var sender = Connect("/system/chat");
        await using var other = Connect("/system/chat");
        var received = new[] { Channel.CreateUnbounded<string>(), Channel.CreateUnbounded<string>() };
        sender.On<string>("Receive", text => received[0].Writer.TryWrite(text));
        other.On<string>("Receive", text => received[1].Writer.TryWrite(text));
        await Task.WhenAll(sender.StartAsync(), other.StartAsync());

        await sender.InvokeAsync("SendAll", "<b>1</b>");
        await sender.InvokeAsync("SendAll", "2");

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        foreach (var channel in received)
        {
            // 番号はほかのテストとも共有するため、続いていることだけを確かめる。
            var first = (await channel.Reader.ReadAsync(timeout.Token)).Split(':', 2);
            var second = (await channel.Reader.ReadAsync(timeout.Token)).Split(':', 2);
            Assert.AreEqual("<b>1</b>", first[1]);
            Assert.AreEqual("2", second[1]);
            Assert.AreEqual(int.Parse(first[0]) + 1, int.Parse(second[0]));
        }
    }

    [TestMethod]
    public async Task 長すぎるメッセージは理由を返し接続は切れない()
    {
        await using var connection = Connect("/echo");
        var received = new TaskCompletionSource<string>();
        connection.On<string>("Receive", received.SetResult);
        await connection.StartAsync();

        var error = await Assert.ThrowsAsync<HubException>(() => connection.InvokeAsync("Send", new string('あ', 1001)));
        StringAssert.Contains(error.Message, "1000文字以内");

        var longest = new string('あ', 1000);
        await connection.InvokeAsync("Send", longest);
        Assert.AreEqual(longest, await received.Task.WaitAsync(TimeSpan.FromSeconds(10)));
    }

    [TestMethod]
    public async Task 複数の値を送受信できる()
    {
        await using var connection = Connect("/system/chat2");
        var received = new TaskCompletionSource<(string, string)>();
        connection.On<string, string>("Receive", (text, text2) => received.TrySetResult((text, text2)));
        await connection.StartAsync();

        await connection.InvokeAsync("SendAll", "hello", 4936);

        Assert.AreEqual(("1:hello*4936", "hogehoge"), await received.Task.WaitAsync(TimeSpan.FromSeconds(10)));
    }
}
