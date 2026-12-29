using EntityFrameworkCoreWebApplication.DbContexts;
using EntityFrameworkCoreWebApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EntityFrameworkCoreWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
	{
        private MyDbContext myDbContext;

        public UserController(MyDbContext context)
        {
            myDbContext = context;
        }

        [HttpGet]
        public async Task<IList<User>> Get()
        {
            return await this.myDbContext.Users.AsNoTracking().ToListAsync();
        }
    }
}
