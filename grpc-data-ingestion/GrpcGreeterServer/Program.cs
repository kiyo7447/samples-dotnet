using GrpcGreeter;
using GrpcGreeter.HostedServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();
builder.Services.AddSingleton<MessageBuffer>();
builder.Services.AddHostedService<PersistentQueueHostedService>();

var app = builder.Build();

app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "gRPCのクライアントから接続してください。");

app.Run();
