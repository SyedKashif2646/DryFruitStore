using DryFruitStore.Models;
using DryFruitStore.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DryFruitStore.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AccountController : Controller
    {
       
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;

        public AccountController(IAuthService authService, IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        //Register Api

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto model)
        {
            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                Role = "User" // 👈 default role
            };

            var result = _authService.Register(user, model.Password);

            if (!result)
                return BadRequest(new { message = "Email already exists" });

            return Ok(new { message = "User registered successfully" });
        }


        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto model)
        {
            var user = _authService.Login(model.Email, model.Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password" });

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                message = "Login successful",
                token
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard")]
        public IActionResult AdminOnly()
        {
            return Ok("Welcome Admin 👑");
        }

    }
}
