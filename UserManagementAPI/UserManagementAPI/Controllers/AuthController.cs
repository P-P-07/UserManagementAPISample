using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;       // ✅ Add this
using System.IdentityModel.Tokens.Jwt;      // ✅ For JwtSecurityTokenHandler
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;


[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]   // ✅ Allow login without a token
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]   // ✅ Allow login without a token
public IActionResult Login()
{
    try
    {

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("SuperSecretKey12345_SuperSecretKey12345"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "TechHiveSolutions",
            audience: "TechHiveSolutionsUsers",
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: creds
        );

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
    catch (Exception ex)
    {
        return StatusCode(500, $"Login failed: {ex.Message}");
    }
}

}
