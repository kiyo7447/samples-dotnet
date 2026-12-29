using System.Net;
using System.Net.Sockets;
using System.Text;

using var serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

// 同じPCからの接続だけを受け付ける。
serverSocket.Bind(new IPEndPoint(IPAddress.Loopback, 5000));
serverSocket.Listen(1);
Console.WriteLine("サーバーがクライアントの接続を待っています...");

using var clientSocket = await serverSocket.AcceptAsync();
Console.WriteLine("クライアントが接続しました。");

// SendAsyncは一部だけを送ることがあるため、NetworkStreamですべて送る。
await using var stream = new NetworkStream(clientSocket);
await stream.WriteAsync(Encoding.UTF8.GetBytes("Hello, Client! こんにちは。"));

// 送信が終わったことを相手に伝える。
clientSocket.Shutdown(SocketShutdown.Send);
