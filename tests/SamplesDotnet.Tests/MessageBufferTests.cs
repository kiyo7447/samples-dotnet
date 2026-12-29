using GrpcGreeter;

namespace SamplesDotnet.Tests;

/// <summary>grpc-data-ingestionの一時バッファー</summary>
[TestClass]
public class MessageBufferTests
{
    [TestMethod]
    public void 取り出すと順番どおりに返して空になる()
    {
        var buffer = new MessageBuffer();
        buffer.Add("1");
        buffer.Add("2");

        CollectionAssert.AreEqual(new[] { "1", "2" }, buffer.TakeAll());
        Assert.IsEmpty(buffer.TakeAll());
    }

    [TestMethod]
    public void 同時に追加してもメッセージを失わない()
    {
        var buffer = new MessageBuffer();
        Parallel.For(0, 10000, i => buffer.Add(i.ToString()));

        Assert.AreEqual(10000, buffer.TakeAll().Distinct().Count());
    }
}
