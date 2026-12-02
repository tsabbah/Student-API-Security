using FirstProjApi1.DataSimulation;
using FirstProjApi1.DTOs.Auth;
using FirstProjApi1.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Mime;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace FirstProjApi1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {


        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;

        public AuthController(ILogger<AuthController> logger, IConfiguration configuration)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        private string CreateAccessToken(ClsStudents student)
        {
            var newAccessToken = CreateAccessToken(student);


            var newRefreshToken = GenerateRefreshToken();

            student.RefreshTokenHash =
                BCrypt.Net.BCrypt.HashPassword(newRefreshToken);

            student.RefreshTokenExpiestAt =
                DateTime.UtcNow.AddDays(7);

            student.RefreshTokenRevokedAt = null;

            _logger.LogInformation("Refresh succeeded. UserId={UserId}, Email={Email}, IP={IP}",student.Id,student.Email,ip);


            return Ok(new TokenResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }


        [HttpPost("logout")]
        public IActionResult Logout([FromBody] LogoutRequest request)
        {
            var student = ClsDataSimulation.StudentsLis
                .FirstOrDefault(s => s.Email == request.Email);

            if (student == null || string.IsNullOrEmpty(student.RefreshTokenHash))
                return Ok();

            bool refreshValid =
                BCrypt.Net.BCrypt.Verify(
                    request.RefreshToken,
                    student.RefreshTokenHash);

            if (!refreshValid)
                return Ok();

            student.RefreshTokenRevokedAt = DateTime.UtcNow;

            return Ok("Logged out successfully");
        }


    }
}
