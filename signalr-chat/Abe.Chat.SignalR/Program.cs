using Abe.Chat;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

var app = builder.Build();

// wwwrootのindex.htmlを表示する。
app.UseFileServer();

app.MapHub<ChatHub>("/system/chat");
app.MapHub<ChatHub2>("/system/chat2");
app.MapHub<EchoHub>("/echo");

app.Run();
