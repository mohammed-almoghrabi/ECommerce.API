using ECommerce.API.Models;
using ECommerce.API.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;

        public AuthController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUo([FromBody] RegisterModel registerModel)
        {
            var result =await _authRepository.RegisterAsync(registerModel);

            if (result.Succeeded)
                return Ok(new { Message = "User registered successfully!" });

            return Unauthorized();
        }
        [HttpPost("signin")]

        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            var result = await _authRepository.LoginAsync(loginModel);
            if (string.IsNullOrEmpty(result))
            {
                return Unauthorized();
            }
            return Ok(result);
        }
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel resepasswordmodel)
        {
            var result = await _authRepository.ResetPasswordAsync(resepasswordmodel);

            if (result == null) return NotFound("User not found");

            if (result.Succeeded)
                return Ok("Password has been reset successfully!");

            return BadRequest(result.Errors);
        }


    }
}
