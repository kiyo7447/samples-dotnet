# 実行方法

このフォルダー（`ipc/gRPC`）で、サーバー側と受信側を先に起動し、もう一方を別のターミナルで実行します。

```powershell
# サーバー
dotnet run --project gRPCServer

# クライアント
dotnet run --project gRPCClient
```

以下は、プロジェクトを最初から作ったときの記録です。作成済みのため、実行する必要はありません。

# 新しく作る手順（記録）
```powershell
# サーバ側
dotnet new -l
dotnet new grpc -n gRPCServer
cd gRPCServer
dotnet build && dotnet run
# クライアント側
dotnet new console -o gRPCClient
cd gRPCClient

# gRPC クライアントを.NETで作成するために必要なパッケージです。
dotnet add package Grpc.Net.Client
# Protocol Buffers（Protobuf）のシリアライゼーション・デシリアライゼーションを担当します。
dotnet add package Google.Protobuf
# .proto ファイルから C# コードを生成するために使用されます。
# つまり、自分で .proto ファイルをコンパイルしてクライアント（またはサーバー）コードを生成する場合は、このパッケージが必要です。
dotnet add package Grpc.Tools

mkdir Protos
# .protoファイルをProtosフォルダにコピー
# .csprojに以下を追加
# <ItemGroup>
#   <Protobuf Include="Protos\*.proto" GrpcServices="Client" />
# </ItemGroup>

dotnet build && dotnet run
```
