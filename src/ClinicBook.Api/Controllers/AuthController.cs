using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ClinicBook.Api.DTOs.Auth;
using ClinicBook.Api.DTOs.Common;
using ClinicBook.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ClinicBook.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new patient account.
    /// </summary>
    [HttpPost("register")]
    [EnableRateLimiting("Auth")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Register(RegisterRequestDto request)
    {
        var result = _authService.Register(request);

        if (!result.Success)
        {
            return Conflict(
                ApiErrorResponse.Create(
                    "EMAIL_ALREADY_REGISTERED",
                    "An account with this email address already exists."));
        }

        return StatusCode(
            StatusCodes.Status201Created,
            result.Response);
    }

    /// <summary>
    /// Authenticates a user and returns a JWT access token.
    /// </summary>
    [HttpPost("login")]
    [EnableRateLimiting("Auth")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login(LoginRequestDto request)
    {
        var result = _authService.Login(request);

        if (!result.Success)
        {
            return Unauthorized(
                ApiErrorResponse.Create(
                    "INVALID_CREDENTIALS",
                    "The email or password is incorrect."));
        }

        return Ok(result.Response);
    }

    /// <summary>
    /// Returns the identity of the currently authenticated user.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return Ok(new
        {
            Id = userId,
            FullName = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue(JwtRegisteredClaimNames.Name),
            Email = User.FindFirstValue(ClaimTypes.Email)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Email),
            Role = User.FindFirstValue(ClaimTypes.Role)
        });
    }
}

