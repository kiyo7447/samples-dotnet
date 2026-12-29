using System.Text;
using RabbitMQ.Client;

var factory = new ConnectionFactory { HostName = "localhost" };

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// RabbitMQ 4.xの新しい版は、durableでもexclusiveでもないキューの作成を拒否する。
await channel.QueueDeclareAsync(queue: "hello", durable: true, exclusive: false, autoDelete: false, arguments: null);

// 1行ずつ送信する。空行または入力の終わりで終了する。
Console.WriteLine("送信するメッセージを入力してください（空行で終了）。");
while (Console.ReadLine() is { Length: > 0 } message)
{
    // Persistentを付けると、受信する前にRabbitMQが再起動してもメッセージが残る。
    await channel.BasicPublishAsync(exchange: "", routingKey: "hello", mandatory: false,
        basicProperties: new BasicProperties { Persistent = true }, body: Encoding.UTF8.GetBytes(message));
    Console.WriteLine($" [x] Sent {message}");
}
