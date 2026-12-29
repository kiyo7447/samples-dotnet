using EntityFrameworkCoreWebApplication.DbContexts;
using EntityFrameworkCoreWebApplication.Models;
using Microsoft.AspNetCore.Http;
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
	public class UserGroupController : ControllerBase
	{
        private MyDbContext myDbContext;

        public UserGroupController(MyDbContext context)
        {
            myDbContext = context;
        }

        [HttpGet]
        public async Task<IList<UserGroup>> Get()
        {
            return await this.myDbContext.UserGroups.AsNoTracking().ToListAsync();
        }
    }
}
