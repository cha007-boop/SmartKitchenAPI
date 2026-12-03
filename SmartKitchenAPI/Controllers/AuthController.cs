using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using KitchenLib.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartKitchenAPI.Models;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartKitchenAPI.Controllers
{
    /// <summary>Provides authentication and registration endpoints.</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IConfiguration _config;
        private IUserService _userService;

        /// <summary>Initializes the authentication controller.</summary>
        public AuthController(IConfiguration config, IUserService authenticator)
        {
            _config = config;
            _userService = authenticator;
        }

        /// <summary>Authenticates a user and returns a JWT.</summary>
        /// <param name="request">The login credentials.</param>
        /// <returns>The authentication result.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            User? user = await _userService.AuthenticateAsync(
                request.Username,
                request.Password
            );

            if (user == null)
                return Unauthorized();

            string token = GenerateJwtToken(user);

            return Ok(new AuthResponse
            {
                Token = token
            });
        }

        /// <summary>Registers a user and returns a JWT.</summary>
        /// <param name="request">The registration details.</param>
        /// <returns>The authentication result.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            try
            {
                User user = await _userService.RegisterAsync(
                    request.Username,
                    request.Password,
                    request.Email
                );

                string token = GenerateJwtToken(user);

                return Ok(new AuthResponse
                {
                    Token = token
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                new Claim(ClaimTypes.Name, user.Username)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(10),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    /// <summary>Contains login credentials submitted by a client.</summary>
    public class LoginRequest
    {
        /// <summary>The username.</summary>
        public string Username { get; set; } = string.Empty;
        /// <summary>The password.</summary>
        public string Password { get; set; } = string.Empty;
    }

}
