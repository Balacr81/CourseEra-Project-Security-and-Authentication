using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyApp.Endpoints
{
    // Demonstrates attribute-based protection using [Authorize].
    // This controller-level attribute ensures all actions require authentication.
    [ApiController]
    [Route("[controller]")]
    [Authorize] // Requires a valid authenticated user. Role checks can be applied via [Authorize(Roles = "...")]
    public class ProtectedController : ControllerBase
    {
        // GET /protected/profile
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            // This endpoint is protected by [Authorize].
            var name = User.Identity?.Name ?? "anonymous";
            var roles = User.Claims.Where(c => c.Type == System.Security.Claims.ClaimTypes.Role).Select(c => c.Value);
            return Ok(new { message = "Authenticated access", user = name, roles });
        }

        // GET /protected/admincheck - demonstrates role-based attribute
        [HttpGet("admincheck")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminCheck()
        {
            // Only users in Admin role can reach here.
            return Ok(new { message = "You are an Admin." });
        }
    }
}