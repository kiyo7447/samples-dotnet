using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

switch (args.FirstOrDefault())
{
    case "s":
        await Send.RunAsync();
        break;
    case "r":
        await Receive.RunAsync();
        break;
    default:
        Console.WriteLine("パラメータは、s（送信）か r（受信）だよ。");
        break;
}

static class Send
{
    public static async Task RunAsync()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };

        await using var connection = await factory.CreateConnectionAsync();
        // RabbitMQの受領を確認する。BasicPublishAsyncは、受領の確認を待ち、拒否されると例外になる。
        await using var channel = await connection.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true));

        // RabbitMQ 4.xの新しい版は、durableでもexclusiveでもないキューの作成を拒否する。
        await channel.QueueDeclareAsync(queue: "hello", durable: true, exclusive: false, autoDelete: false, arguments: null);

        // 1行ずつ送信する。空行または入力の終わりで終了する。
        Console.WriteLine("送信するメッセージを入力してください（空行で終了）。");
        while (Console.ReadLine() is { Length: > 0 } message)
        {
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
        }
    }
}

static class Receive
{
    public static async Task RunAsync()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };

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
    }
}
