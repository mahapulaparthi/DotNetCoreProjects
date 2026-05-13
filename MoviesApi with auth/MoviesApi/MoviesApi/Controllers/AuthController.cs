using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesApi.Business;
using MoviesApi.Dtos;

namespace MoviesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> RegisterUser(RegisterUserDto userDto)
        {
            bool status = _authService.RegisterUser(userDto);
            if(status)
            {
                return Ok("User registered successfully");
            }
            return BadRequest("Username already exists");
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var token = _authService.Login(loginDto);
            if (token.Contains("Invalid"))
                return Unauthorized(new { error = token });

            return Ok(new { Token = token });
        }
    }
}
