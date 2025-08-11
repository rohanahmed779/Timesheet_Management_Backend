using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Timesheet_Management_System.Auth;
using Timesheet_Management_System.DTO;
using Timesheet_Management_System.Models.Entities;

namespace Timesheet_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        public AuthLogic auth;
        private readonly UserManager<ApplicationUser> _userManager;


        public AuthController(AuthLogic auth, UserManager<ApplicationUser> userManager)
        {
            this.auth = auth;
            _userManager = userManager;
        }


        [HttpPost("RegisterAdmin")]
        public async Task<IActionResult> RegisterAdmin([FromBody] UserDTO dto)
        {
            var reg= await auth.RegisterAdmin(dto);
            return Ok(reg);

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            
            var login=await auth.Login(dto);
            return Ok(login);
        }

        [HttpPost("Roles")]
        public async Task <IActionResult> Roles()
        {
            await auth.CreateRoles();
            return Ok("Roles Created!");
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokendto dto)
        {
            var result = await auth.RefreshToken(dto.AccessToken, dto.RefreshToken);

            return Ok(result);
        }

       





    }
}
