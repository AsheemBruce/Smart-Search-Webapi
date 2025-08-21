using Librarys.Dtos;
using Librarys.Tables;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartSearchAPI.Domains;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartSearchAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly SmartSearchDbcontext dbContext;
        private readonly IConfiguration configuration;

        public UsersController(SmartSearchDbcontext dbContext, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }
        [HttpPost]
        [Route("Saveusers")]
        public async Task<IActionResult> Createuser([FromBody] UserDto dto)
        {
            var users = new Users()
            {
                Name = dto.Name,
                Email = dto.Email,
                Place = dto.Place,
                Password = dto.Password,
                RoleId = dto.RoleId
            };

            dbContext.users.Add(users);
            await dbContext.SaveChangesAsync(); // optional: use async

            return Ok(users);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserById([FromRoute] int id)
        {
            var user = await dbContext.users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
            {
                return NotFound($"No user found with ID {id}");
            }
            return Ok(user);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await dbContext.users.ToListAsync();
            return Ok(users);
        }



        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateUser(int id, [FromBody] UserDto model)
        {
            var result = await dbContext.users.FirstOrDefaultAsync(p => p.Id == id);
            if (result == null)
            {
                return NotFound();

            }
            else
            {
                result.Name = model.Name;
                result.Email = model.Email;
                result.Password = model.Password;
                result.Place = model.Place;
                await dbContext.SaveChangesAsync();
                return Ok(result);
            }

        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = dbContext.users.Find(id);
            if (user == null)
                return NotFound("User not found");

            dbContext.users.Remove(user);
            dbContext.SaveChanges();
            return Ok();
        }
        [Route("token")]
        [HttpPost]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            // 1. Check email & password match aagudhaa
            var user = dbContext.users
                .FirstOrDefault(u => u.Email == dto.Email && u.Password == dto.Password);

            // 2. Illa na Unauthorized
            if (user == null)
                return Unauthorized("Invalid email or password");

            // 3. Null check for safety
            if (user.Id == null || user.RoleId == null || user.Name == null)
                return BadRequest("User details missing. DB la values check pannunga.");

            // 4. Token-ku claims ready pannurathu
            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.Email ?? ""),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()!),
        new Claim(ClaimTypes.Name, user.Name!),
        new Claim(ClaimTypes.Role, user.RoleId.ToString()!)
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 5. Token create pannanum
            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

            // 6. Response prepare pannanum
            var response = new TokenDto
            {
                Token = jwtToken,
                RoleId = (int)user.RoleId!,
                Id = (int)user.Id!,
                Name = user.Name ?? ""
            };

            return Ok(response);
        }

    }

}

