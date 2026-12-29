using Confluent.Kafka;

var config = new ConsumerConfig
{
    BootstrapServers = args.FirstOrDefault() ?? "localhost:9092",
    // docker-compose.ymlはIPv4だけで待ち受ける。localhostをIPv6として試すと、接続が遅れるか失敗する。
    BrokerAddressFamily = BrokerAddressFamily.V4,
    GroupId = "test-group",
    // このグループで初めて読むときは、先頭のメッセージから読む。
    AutoOffsetReset = AutoOffsetReset.Earliest,
    // コンシューマーを先に起動して、トピックがまだ無いときに作成させる。
    AllowAutoCreateTopics = true,
    // 読み終えた位置は、処理が終わってからStoreOffsetで記録する。既定では、処理する前に記録される。
    EnableAutoOffsetStore = false
};

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true; // プロセスをすぐに終了させず、後始末をする。
    cts.Cancel();
};

using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
consumer.Subscribe("test-topic");
Console.WriteLine("受信を待っています（Ctrl+Cで終了）。");

try
{
    while (true)
    {
        try
        {
            var result = consumer.Consume(cts.Token);
            Console.WriteLine($"受信: '{result.Message.Value}' at: '{result.TopicPartitionOffset}'");
            consumer.StoreOffset(result);
        }
        catch (ConsumeException e) when (!e.Error.IsFatal)
        {
            Console.WriteLine($"エラーが発生しました: {e.Error.Reason}");
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("終了します。");
}
finally
{
    // グループから抜けて、読み終えた位置を確定する。
    consumer.Close();
}
