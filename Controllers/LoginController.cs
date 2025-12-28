using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserCrudApi.Models;

namespace UserCrudApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class LoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public LoginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Login(LoginDTO model)
        {
            if ( !ModelState.IsValid )
                return BadRequest("Policy, username and password required");

            var rawPolicy = (model.Policy ?? "").Trim();
            var policy =
                rawPolicy.Equals("google" , StringComparison.OrdinalIgnoreCase) ? "Google" :
                rawPolicy.Equals("microsoft" , StringComparison.OrdinalIgnoreCase) ? "Microsoft" :
                "Local";

            string secret;
            string issuer;
            string audience;

            switch ( policy )
            {
                case "Google":
                    secret = _configuration["JWTSecretforGoogle"];
                    issuer = _configuration["GoogleIssuer"];
                    audience = _configuration["GoogleAudience"];
                    break;

                case "Microsoft":
                    secret = _configuration["JWTSecretMicrosoft"];
                    issuer = _configuration["MicrosoftIssuer"];
                    audience = _configuration["MicrosoftAudience"];
                    break;

                default:
                    secret = _configuration["JWTSecretLocal"];
                    issuer = _configuration["LocalIssuer"];
                    audience = _configuration["LocalAudience"];
                    policy = "Local";
                    break;
            }

            if ( string.IsNullOrWhiteSpace(secret) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience) )
                return Problem("JWT configuration missing" , statusCode: 500);

            var expectedUser = _configuration[$"PolicyUsers:{policy}:Username"];
            var expectedPass = _configuration[$"PolicyUsers:{policy}:Password"];

            if ( string.IsNullOrWhiteSpace(expectedUser) ||
                string.IsNullOrWhiteSpace(expectedPass) )
                return Problem("Login configuration missing" , statusCode: 500);

            if ( model.Username != expectedUser || model.Password != expectedPass )
                return Unauthorized("Invalid username or password");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim("policy", policy)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key , SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer ,
                audience: audience ,
                claims: claims ,
                expires: DateTime.UtcNow.AddHours(4) ,
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new LoginResponseDTO
            {
                Username = model.Username ,
                token = jwt
            });
        }
    }
}
