namespace WebAppdotNet6JWT.Models;

public class Users
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string UserName { get; init; }

    public required string EmailId { get; init; }

    /// <summary>ハッシュ化したパスワード。平文では持たない。</summary>
    public string PasswordHash { get; set; } = "";
}

/// <summary>APIで返すユーザー情報。パスワードの情報は含めない。</summary>
public record UserSummary(Guid Id, string UserName, string EmailId);
