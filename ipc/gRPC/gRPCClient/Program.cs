using Grpc.Net.Client;
using gRPCServer;

using var channel = GrpcChannel.ForAddress(args.FirstOrDefault() ?? "http://localhost:5010");
var client = new Hello.HelloClient(channel);

var reply = await client.SayHelloAsync(
    new HelloRequest { Name = "World" },
    deadline: DateTime.UtcNow.AddSeconds(10));

Console.WriteLine("Greeting: " + reply.Message);
