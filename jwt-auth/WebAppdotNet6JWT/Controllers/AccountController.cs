using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAppdotNet6JWT.Models;
using WebAppdotNet6JWT.Services;

namespace WebAppdotNet6JWT.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class AccountController(JwtSettings jwtSettings, UserStore users) : ControllerBase
{
    /// <summary>ユーザー名とパスワードを確認して、トークンを発行する。</summary>
    [HttpPost]
    public ActionResult<UserTokens> GetToken(UserLogins userLogins)
    {
        var user = users.Authenticate(userLogins.UserName, userLogins.Password);
        if (user is null)
        {
            // どちらが間違っているかは伝えない。
            return Unauthorized("ユーザ名もしくは、パスワードが間違っています。");
        }

        return JwtHelpers.JwtHelpers.CreateToken(user, jwtSettings);
    }

    /// <summary>ユーザーの一覧を返す。トークンが必要。</summary>
    [HttpGet]
    [Authorize]
    public IEnumerable<UserSummary> GetList() => users.GetAll();
}
