using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DF.Helios.HelperAPI.BO;
using DF.Helios.Integration.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DF.Helios.HelperAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly HeliosApiSettings _settings;
        public TokenController(IOptions<HeliosApiSettings> settings)
        {
            this._settings = settings.Value;
        }

        [HttpPost]
        public IActionResult GetToken([FromBody] LoginRequest request)
        {
            // validate username/password here
            if (request.Username != this._settings.ThisApiUser || request.Password != this._settings.ThisApiPassword)
                return Unauthorized();

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("AsetaDF-4c23a2a9-7187-449a-8115-b87c09f16656");

            var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
            {
                Expires = DateTime.UtcNow.AddHours(4),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            });

            return Ok(new { token = tokenHandler.WriteToken(token) });
        }
    }
}