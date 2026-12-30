using Microsoft.AspNetCore.Identity;
using WebAppdotNet6JWT.Models;

namespace WebAppdotNet6JWT.Services;

/// <summary>
/// サンプル用のユーザー一覧。実際のアプリではデータベースから取得する。
/// パスワードが公開されているため、開発環境だけで登録する。
/// </summary>
public class UserStore
{
    private readonly PasswordHasher<Users> hasher = new();
    private readonly List<Users> users;

    public UserStore(IHostEnvironment environment)
    {
        users = !environment.IsDevelopment() ? [] :
        [
            // IDはトークンに入る。起動のたびに変わると、再起動の前に発行したトークンと一致しなくなるため、固定する。
            Create("6f0a3c52-0d0b-4c0e-9a53-1f6f6a6f0001", "Admin", "admin@example.com", "Admin"),
            Create("6f0a3c52-0d0b-4c0e-9a53-1f6f6a6f0002", "User1", "user1@example.com", "Admin"),
        ];
    }

    public IEnumerable<UserSummary> GetAll() => users.Select(u => new UserSummary(u.Id, u.UserName, u.EmailId));

    /// <summary>トークンのユーザーが、今も登録されているかを調べる。</summary>
    public bool Exists(string? id) => Guid.TryParse(id, out var userId) && users.Any(u => u.Id == userId);

    /// <summary>ユーザー名とパスワードの両方が正しいときだけ、ユーザーを返す。</summary>
    public Users? Authenticate(string userName, string password)
    {
        var user = users.FirstOrDefault(u => u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));
        if (user is null)
        {
            return null;
        }

        return hasher.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed
            ? null
            : user;
    }

    private Users Create(string id, string userName, string emailId, string password)
    {
        var user = new Users { Id = Guid.Parse(id), UserName = userName, EmailId = emailId };
        user.PasswordHash = hasher.HashPassword(user, password);
        return user;
    }
}
