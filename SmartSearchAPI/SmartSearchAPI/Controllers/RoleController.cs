using Librarys.Dtos;
using Librarys.Tables;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSearchAPI.Domains;
using System.Data;


namespace SmartSearchAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly SmartSearchDbcontext dbContext;

        public RoleController(SmartSearchDbcontext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        [Route("AddRole")]
        public async Task<IActionResult> SaveRoles(RoleDto dto)
        {
            var role = new Roles()
            {
                Rolename = dto.Rolename,
            };
            await dbContext.roles.AddAsync(role);
            await dbContext.SaveChangesAsync();
            return Ok();
        }
        [HttpGet]
        [Route("GetRoles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles=dbContext.roles.ToList();
            return Ok(roles);
        }
    
    }
}
