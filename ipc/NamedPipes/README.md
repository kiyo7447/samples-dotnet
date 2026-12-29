# Named Pipes Version 1
## プロジェクトの作成から実行まで。
```powershell
# サーバサイド
dotnet new console -o NamedPipeServer
cd NamedPipeServer
dotnet build && dotnet run
# クライアントサイド
dotnet new console -o NamedPipeClient
cd NamedPipeClient
dotnet build && dotnet run
```
# Named Pipes Version 2
## プロジェクトの作成から実行まで。
```powershell
# サーバサイド
dotnet new console -o TwoWayNamedPipeServer
cd TwoWayNamedPipeServer
dotnet build && dotnet run
# クライアントサイド
dotnet new console -o TwoWayNamedPipeClient
cd TwoWayNamedPipeClient
dotnet build && dotnet run
```
# 日本語の文字化けについて

コンソールの文字コードが原因で、双方向のサンプルの日本語が化けることがあります。サーバーとクライアントの両方で、`Console.InputEncoding` と `Console.OutputEncoding` をUTF-8にして対応しています。パイプの通信は、`StreamReader` と `StreamWriter` の既定でUTF-8になります。
