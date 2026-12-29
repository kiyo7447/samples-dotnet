using GrpcGreeter;
using GrpcGreeter.HostedServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace SamplesDotnet.Tests;

/// <summary>grpc-data-ingestionの一時バッファーと永続化</summary>
[TestClass]
public class MessageBufferTests
{
    [TestMethod]
    public async Task 取り出すと順番どおりに返して空になる()
    {
        var buffer = new MessageBuffer();
        await buffer.AddAsync("1");
        await buffer.AddAsync("2");

        CollectionAssert.AreEqual(new[] { "1", "2" }, buffer.TakeAll());
        Assert.IsEmpty(buffer.TakeAll());
    }

    [TestMethod]
    public async Task 追加と取り出しが同時でもメッセージは1回ずつ届く()
    {
        // 容量より多く追加して、空きを待つ動作も確かめる。
        var buffer = new MessageBuffer(capacity: 100);
        var writers = Task.WhenAll(Enumerable.Range(0, 10).Select(n => Task.Run(async () =>
        {
            for (var i = 0; i < 1000; i++)
            {
                await buffer.AddAsync($"{n}-{i}");
            }
        })));

        var received = new List<string>();
        while (!writers.IsCompleted)
        {
            received.AddRange(buffer.TakeAll());
            await Task.Yield();
        }
        await writers;
        received.AddRange(buffer.TakeAll());

        Assert.HasCount(10000, received);
        Assert.AreEqual(10000, received.Distinct().Count());
    }

    [TestMethod]
    public async Task 停止するときの書き込みに失敗してもやり直して順番どおりに保存する()
    {
        var buffer = new MessageBuffer();
        using var service = new FailingService(buffer, failures: 2);
        await service.StartAsync(CancellationToken.None);
        await buffer.AddAsync("1");
        await buffer.AddAsync("2");

        await service.StopAsync(CancellationToken.None);

        CollectionAssert.AreEqual(new[] { "1", "2" }, service.Written);
    }

    /// <summary>最初の数回だけ書き込みに失敗する。</summary>
    private sealed class FailingService(MessageBuffer buffer, int failures) : PersistentQueueHostedService(
        buffer, new ConfigurationBuilder().Build(), NullLogger<PersistentQueueHostedService>.Instance)
    {
        private int remaining = failures;

        public List<string> Written { get; } = [];

        protected override int Write(IReadOnlyList<string> messages)
        {
            if (remaining-- > 0)
            {
                throw new IOException("書き込めません。");
            }
            Written.AddRange(messages);
            return 0;
        }
    }
}
