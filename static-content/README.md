# ASP.NET Core 静的コンテンツ配信の高速化サンプル

ASP.NET Coreで静的コンテンツを配信するときの、パフォーマンス向上を試したサンプルです。

## 構成

`StaticContentSiteASPNETCoreFullPerformance/` の主なファイルは次のとおりです。

- `Program.cs`: 応答の圧縮と `MapStaticAssets` の設定
- `wwwroot/`: 静的コンテンツ
- `Dockerfile`: コンテナー用の定義

## 環境

.NET 10 SDK

## 実行方法

```sh
dotnet run --project StaticContentSiteASPNETCoreFullPerformance
```

## 参考

- [Boost ASP.NET Core Performance With Static Content](https://khalidabuhakmeh.com/boost-aspnet-core-performance-with-static-content)
