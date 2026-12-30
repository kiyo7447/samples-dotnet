# gRPCによる大量データの取り込み

## 環境

- .NET 10 SDK
- `GrpcClinetConsoleAppLegacy` は.NET Framework 4.8とWindows 11（またはWindows Server 2022）以降

## 実行方法

```sh
dotnet run --project GrpcGreeterServer
dotnet run --project GrpcClinetConsoleApp -- https://localhost:5001 1
dotnet run --project DequeueClientConsoleApp
```

- HTTPSの証明書のエラーになるときは、先に `dotnet dev-certs https --trust` を実行します。
- `GrpcClinetConsoleApp` の引数は、接続先と送信回数です。送信回数を省略すると、送信を続けます。
- キューは一時フォルダーに保存します。変更するときは、サーバーの `QueuePath` と、取り出し側の `AppSettings:QueuePath` に同じ絶対パスを指定します。

## 応答の意味

- サーバーは、メッセージをファイルに書き込んでから成功を返します。成功を受け取ったメッセージは、サーバーが停止しても失われません。
- エラーやタイムアウトのときは、書き込まれたかどうかが分かりません。再送すると、同じメッセージが2件になることがあります。
- 1件の上限は64KB、書き込み待ちの上限は2,000件です。上限に達すると、空くまで応答を待たせます。

以下の画像と数値は、2020年に.NET Core 3.1で測定したものです。当時は、書き込む前に成功を返していました。

# RealTimeBigDataWorkloadProcess
大量の受信データを効率よく取り込む
- 実際の処理中のPCの利用状況
![2020-09-04_16h03_33](https://user-images.githubusercontent.com/3734512/92209693-67c42880-eec8-11ea-91f5-c7cf0f1d82de.png)

# GrpcGreeterServer
メッセージの受信サービス（非同期のホステッドサービスで永続化を一括で非同期化）
- 50msで1,000メッセージを処理可能（メッセージサイズ12Kbyte）
![2020-09-04_16h03_50](https://user-images.githubusercontent.com/3734512/92209703-6c88dc80-eec8-11ea-9bdf-39a5e8a84b5b.png)

# GrpcClinetConsoleApp
メッセージ送信のクライアント。一回あたり１００メッセージを送信する。本稼働の実際のメッセージは、１メッセージ2kbとみている。
- クライアントは10プロセスを立ち上げ、ランダム間隔（100ms～5000ms）で１送信当たり100メッセージを送信する。（メッセージサイズ12Kbyte）
![2020-09-04_16h04_09](https://user-images.githubusercontent.com/3734512/92209723-727ebd80-eec8-11ea-929b-a5ab5eeb0cb1.png)

# DequeueClientConsoleApp
受信メッセージの刈り取り処理。複数起動して処理する。
- 1,000メッセージの取り出しを50ms～100msで取り出して処理します。（メッセージサイズ12Kbyte）
![2020-09-04_16h03_57](https://user-images.githubusercontent.com/3734512/92209715-6f83cd00-eec8-11ea-81b3-8a6678d1dd10.png)

# 課題
処理性能では、DISK I/Oがボトルネックとなっていますので、永続キュー（DiskQueue）をディスク分散させて性能を稼ぐ必要があるとみています。
私のPCでは二本目のNVMeが刺さらない、、、10世代のXPS15か、ThinkPadが欲しいところです。
とはいえ、秒間１万メッセージが捌ければ今のテーマのユーザ要件は十分に満たしています。

# ログ
一括Dequeue処理, cnt=6,776, 処理時間=566ms（メッセージサイズ2Kbyte）

