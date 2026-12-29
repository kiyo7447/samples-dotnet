using System.Text;
using RabbitMQ.Client;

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

const string message = "Hello RabbitMQ!";
// Persistentを付けると、受信する前にRabbitMQが再起動してもメッセージが残る。
await channel.BasicPublishAsync(exchange: "", routingKey: "hello", mandatory: false,
    basicProperties: new BasicProperties { Persistent = true }, body: Encoding.UTF8.GetBytes(message));

Console.WriteLine($" [x] Sent {message}");
