# .NET 6 Web API の JWT 認証サンプル

.NET 6のWeb APIで、JWTトークンによる認証と認可を試したサンプルです。

## 構成

`WebAppdotNet6JWT/` の主なファイルは次のとおりです。

- `Controllers/AccountController.cs`: アカウント関連のAPI
- `Controllers/WeatherForecastController.cs`: サンプルAPI
- `JwtHelpers/`: JWT関連の補助処理
- `Extensions/`: サービス登録の拡張メソッド

## 環境

- .NET 6
- Swagger（トークンを指定してAPIを試せます）

## 参考

- [JWT Token Authentication And Authorizations In .Net Core 6.0 Web API](https://www.c-sharpcorner.com/article/jwt-token-authentication-and-authorizations-in-net-core-6-0-web-api/)
