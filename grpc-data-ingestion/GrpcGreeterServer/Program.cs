using GrpcGreeter;
using GrpcGreeter.HostedServices;

var builder = WebApplication.CreateBuilder(args);

// 1件の上限。MessageBufferの件数の上限と合わせて、メモリーの使用量を抑える（既定は4MB）。
builder.Services.AddGrpc(options => options.MaxReceiveMessageSize = 64 * 1024);
builder.Services.AddSingleton<MessageBuffer>();
builder.Services.AddHostedService<PersistentQueueHostedService>();

var app = builder.Build();

app.MapGrpcService<GreeterService>();
app.MapGet("/", () => "gRPCのクライアントから接続してください。");

app.Run();
