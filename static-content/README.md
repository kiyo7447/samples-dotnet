# ASP.NET Core 静的コンテンツ配信の高速化サンプル

ASP.NET Coreで静的コンテンツを配信するときの、パフォーマンス向上を試したサンプルです。

## 構成

`StaticContentSiteASPNETCoreFullPerformance/` の主なファイルは次のとおりです。

- `Startup.cs`: ミドルウェアの設定
- `wwwroot/`: 静的コンテンツ
- `Dockerfile`: コンテナー用の定義

## 環境

- .NET 5

## 参考

- [Boost ASP.NET Core Performance With Static Content](https://khalidabuhakmeh.com/boost-aspnet-core-performance-with-static-content)
