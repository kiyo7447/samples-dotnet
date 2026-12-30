using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

var factory = new ConnectionFactory
{
    // Dockerで設定した認証情報（ipc/RabbitMQ/Dockerfile）
    HostName = "localhost",
    UserName = "admin",
    Password = "admin"
};

await using var connection = await factory.CreateConnectionAsync();
// RabbitMQの受領を確認する。BasicPublishAsyncは、受領の確認を待ち、拒否されると例外になる。
await using var channel = await connection.CreateChannelAsync(
    new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true));

// RabbitMQ 4.xの新しい版は、durableでもexclusiveでもないキューの作成を拒否する。
await channel.QueueDeclareAsync(queue: "hello", durable: true, exclusive: false, autoDelete: false, arguments: null);

const string message = "Hello RabbitMQ!";
// Persistentを付けると、受信する前にRabbitMQが再起動してもメッセージが残る。
// mandatoryを付けると、キューがなくて届かないときも例外になる。
try
{
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    await channel.BasicPublishAsync(exchange: "", routingKey: "hello", mandatory: true,
        basicProperties: new BasicProperties { Persistent = true }, body: Encoding.UTF8.GetBytes(message),
        cancellationToken: timeout.Token);
}
catch (Exception ex) when (ex is RabbitMQClientException or OperationCanceledException)
{
    Console.Error.WriteLine($"送信を確認できませんでした。{ex.Message}");
    Environment.ExitCode = 1;
    return;
}
Console.WriteLine($" [x] Sent {message}");
