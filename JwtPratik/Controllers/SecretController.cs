using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtPratik.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SecretController : ControllerBase
{
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        // Token’daki kimlik bilgilerine erişim örneği:
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value;

        return Ok(new { message = "Yetkili erişim!", userId, email, time = DateTime.UtcNow });
    }
}
