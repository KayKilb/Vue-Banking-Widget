using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BankingWidgetApi.Controllers;

// Handles JWT session validation and member-level access checks for the Alkami host portal
[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ILogger<AuthController> _logger;

    public AuthController(ILogger<AuthController> logger)
    {
        _logger = logger;
    }

    // Verifies the incoming JWT Bearer token and returns the active member's scopes
    [Authorize]
    [HttpGet("session")]
    public IActionResult ValidateMemberSession()
    {
        var authenticatedMemberId = User.FindFirstValue("member_id");
        var scopes = User.FindFirstValue("scope") ?? string.Empty;

        if (string.IsNullOrEmpty(authenticatedMemberId))
        {
            _logger.LogWarning("Rejected token missing required member_id claim.");
            return Unauthorized(new { Error = "Invalid session token: missing member_id claim." });
        }

        return Ok(new
        {
            Authenticated = true,
            MemberId = authenticatedMemberId,
            GrantedScopes = scopes.Split(' ', StringSplitOptions.RemoveEmptyEntries),
            SessionPolicy = "15-Minute Sliding Window"
        });
    }

    // Ensures the JWT member_id matches the requested account owner (prevents cross-member access)
    public static bool IsAuthorizedForMember(ClaimsPrincipal user, string requestedMemberId)
    {
        var tokenMemberId = user.FindFirstValue("member_id");
        return !string.IsNullOrEmpty(tokenMemberId) &&
               string.Equals(tokenMemberId, requestedMemberId, StringComparison.OrdinalIgnoreCase);
    }
}
