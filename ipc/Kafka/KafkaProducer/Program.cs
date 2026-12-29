using Confluent.Kafka;

var config = new ProducerConfig
{
    BootstrapServers = args.FirstOrDefault() ?? "localhost:9092",
    // docker-compose.ymlはIPv4だけで待ち受ける。localhostをIPv6として試すと、接続が遅れるか失敗する。
    BrokerAddressFamily = BrokerAddressFamily.V4,
    // すべての複製に書き込まれるまで待ち、再送による重複も防ぐ。
    EnableIdempotence = true
};

using var producer = new ProducerBuilder<Null, string>(config).Build();

var failed = 0;
for (var i = 0; i < 100; i++)
{
    // Produceは送信を待たない。結果は、配信レポートで受け取る。
    producer.Produce("test-topic", new Message<Null, string> { Value = $"メッセージ {i}" }, report =>
    {
        if (report.Error.IsError)
        {
            Interlocked.Increment(ref failed);
            Console.WriteLine($"エラーが発生しました: {report.Error.Reason}");
        }
        else
        {
            Console.WriteLine($"メッセージを送信しました: {report.Value}");
        }
    });
}

// 終了する前に、すべての送信が終わるまで待つ。
var remaining = producer.Flush(TimeSpan.FromSeconds(10));
Console.WriteLine($"完了: 失敗={failed}, 未送信={remaining}");
return failed + remaining == 0 ? 0 : 1;
