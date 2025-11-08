using AutoMapper;
using BusinessObjects.Models;
using FPolyLibrary.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FPolyLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Fa25Prn232Context dbContext;
        private readonly IMapper mapper;

        public AuthController(Fa25Prn232Context dbContext, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
        }
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == loginRequestDTO.Email);
            if (user == null) return Unauthorized();
            if (user.PasswordHash != loginRequestDTO.PasswordHash) return Unauthorized();
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetInt32("Role", user.Role);

            return Ok(mapper.Map<User>(user));
        }

        [HttpPost]
        [Route("logout")]
        public IActionResult logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logout successfully" });
        }
    }
}
