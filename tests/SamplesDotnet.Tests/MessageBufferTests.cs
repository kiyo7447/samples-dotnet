using System.Text;
using GrpcGreeter;
using GrpcGreeter.HostedServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace SamplesDotnet.Tests;

/// <summary>grpc-data-ingestionの一時バッファーと永続化</summary>
[TestClass]
public class MessageBufferTests
{
    private static Task Add(MessageBuffer buffer, string text, CancellationToken token = default) =>
        buffer.AddAsync(Encoding.UTF8.GetBytes(text), token);

    private static string[] Texts(IEnumerable<MessageBuffer.Item> items) =>
        items.Select(item => Encoding.UTF8.GetString(item.Message)).ToArray();

    [TestMethod]
    public async Task 書き込みが終わるまで追加は完了しない()
    {
        var buffer = new MessageBuffer();
        var first = Add(buffer, "1");
        var second = Add(buffer, "2");

        var items = buffer.TakeAll();
        CollectionAssert.AreEqual(new[] { "1", "2" }, Texts(items));
        Assert.IsEmpty(buffer.TakeAll());
        await Task.Delay(50);
        Assert.IsFalse(first.IsCompleted || second.IsCompleted, "書き込みの前に完了した");

        buffer.Complete(items);
        await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(10));
    }

    [TestMethod]
    public async Task 取り出した後も書き込みが終わるまでは容量に数える()
    {
        var buffer = new MessageBuffer(capacity: 2);
        _ = Add(buffer, "1");
        _ = Add(buffer, "2");
        var items = buffer.TakeAll();

        // 上限に達しているため、空くまで待つ。
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        await Assert.ThrowsAsync<OperationCanceledException>(() => Add(buffer, "3", timeout.Token));
        Assert.IsEmpty(buffer.TakeAll());

        buffer.Complete(items);
        _ = Add(buffer, "4");
        CollectionAssert.AreEqual(new[] { "4" }, Texts(buffer.TakeAll()));
    }

    [TestMethod]
    public async Task 同時に追加してもメッセージは1回ずつ書き込まれる()
    {
        // 容量より多く追加して、空きを待つ動作も確かめる。
        var buffer = new MessageBuffer(capacity: 100);
        using var service = new FailingService(buffer, failures: 0);
        await service.StartAsync(CancellationToken.None);

        await Task.WhenAll(Enumerable.Range(0, 5000).Select(n => Add(buffer, n.ToString()))).WaitAsync(TimeSpan.FromSeconds(30));
        await service.StopAsync(CancellationToken.None);

        Assert.HasCount(5000, service.Written);
        Assert.AreEqual(5000, service.Written.Distinct().Count());
    }

    [TestMethod]
    public async Task 書き込みに失敗してもやり直して順番どおりに保存する()
    {
        var buffer = new MessageBuffer();
        using var service = new FailingService(buffer, failures: 2);
        await service.StartAsync(CancellationToken.None);
        var added = Task.WhenAll(Add(buffer, "1"), Add(buffer, "2"));

        await added.WaitAsync(TimeSpan.FromSeconds(10));
        await service.StopAsync(CancellationToken.None);

        CollectionAssert.AreEqual(new[] { "1", "2" }, service.Written);
    }

    [TestMethod]
    public async Task 書き込めないまま停止したメッセージは成功にならない()
    {
        var buffer = new MessageBuffer();
        using var service = new FailingService(buffer, failures: int.MaxValue);
        await service.StartAsync(CancellationToken.None);
        var added = Add(buffer, "1");

        await service.StopAsync(CancellationToken.None);

        Assert.IsFalse(added.IsCompleted, "書き込めなかったのに成功になった");
        Assert.IsEmpty(service.Written);
    }

    /// <summary>最初の数回だけ書き込みに失敗する。</summary>
    private sealed class FailingService(MessageBuffer buffer, int failures) : PersistentQueueHostedService(
        buffer, new ConfigurationBuilder().Build(), NullLogger<PersistentQueueHostedService>.Instance)
    {
        private int remaining = failures;

        public List<string> Written { get; } = [];

        protected override int Write(IReadOnlyList<byte[]> messages)
        {
            if (remaining-- > 0)
            {
                throw new IOException("書き込めません。");
            }
            Written.AddRange(messages.Select(Encoding.UTF8.GetString));
            return 0;
        }
    }
}
