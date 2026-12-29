using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var factory = new ConnectionFactory
{
    // Dockerで設定した認証情報（ipc/RabbitMQ/Dockerfile）
    HostName = "localhost",
    UserName = "admin",
    Password = "admin"
};

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// RabbitMQ 4.xの新しい版は、durableでもexclusiveでもないキューの作成を拒否する。
await channel.QueueDeclareAsync(queue: "hello", durable: true, exclusive: false, autoDelete: false, arguments: null);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (_, ea) =>
{
    var message = Encoding.UTF8.GetString(ea.Body.Span);
    Console.WriteLine($" [x] Received {message}");
    // 処理が終わってから確認を返す。その前に終了すると、メッセージはもう一度届く。
    await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
};

await channel.BasicConsumeAsync(queue: "hello", autoAck: false, consumer: consumer);

Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();
