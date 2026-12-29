using System.Net;
using System.Net.Sockets;
using System.Text;

using var clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

await clientSocket.ConnectAsync(new IPEndPoint(IPAddress.Loopback, 5000));
Console.WriteLine("サーバーに接続しました。");

// TCPではメッセージの区切りがなく、分割して届くことがある。サーバーが送信を終えるまで読む。
await using var stream = new NetworkStream(clientSocket);
using var reader = new StreamReader(stream, Encoding.UTF8);
var message = await reader.ReadToEndAsync();
Console.WriteLine($"受信メッセージ: {message}");
