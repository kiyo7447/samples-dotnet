namespace WebAppdotNet6JWT.Models;

/// <summary>ログインに成功したときの応答</summary>
public record UserTokens(string Token, string UserName, Guid Id, DateTimeOffset ExpiredTime);
