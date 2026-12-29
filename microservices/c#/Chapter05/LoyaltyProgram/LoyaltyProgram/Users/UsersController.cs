namespace LoyaltyProgram.Users
{
  using System;
  using System.Collections.Concurrent;
  using System.Threading;
  using Microsoft.AspNetCore.Mvc;

  [Route("/users")]
  public class UsersController : ControllerBase
  {
    private static readonly ConcurrentDictionary<int, LoyaltyProgramUser> RegisteredUsers = new();
    private static int lastUserId = -1;

    [HttpGet("{userId:int}")]
    public ActionResult<LoyaltyProgramUser> GetUser(int userId) => 
      RegisteredUsers.TryGetValue(userId, out var user)
        ? Ok(user)
        : NotFound();
    
    [HttpPost("")]
    public ActionResult<LoyaltyProgramUser> CreateUser([FromBody] LoyaltyProgramUser user)
    {
      if (user == null)
        return BadRequest();
      var newUser = RegisterUser(user);
      return Created(new Uri($"/users/{newUser.Id}", UriKind.Relative), newUser);
    }

    [HttpPut("{userId:int}")]
    public ActionResult<LoyaltyProgramUser> UpdateUser(
      int userId,
      [FromBody] LoyaltyProgramUser user)
    {
      if (user == null)
        return BadRequest();
      if (!RegisteredUsers.ContainsKey(userId))
        return NotFound();
      // 本文のIDではなく、URLのIDを使う。
      return RegisteredUsers[userId] = user with { Id = userId, Settings = user.Settings ?? new() };
    }

    private LoyaltyProgramUser RegisterUser(LoyaltyProgramUser user)
    {
      var userId = Interlocked.Increment(ref lastUserId);
      return RegisteredUsers[userId] = user with { Id = userId, Settings = user.Settings ?? new() };
    }
  }
}