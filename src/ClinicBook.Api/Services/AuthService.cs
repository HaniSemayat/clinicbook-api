using ClinicBook.Api.Data;
using ClinicBook.Api.DTOs.Auth;
using ClinicBook.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace ClinicBook.Api.Services;

public class AuthService : IAuthService
{
    private readonly InMemoryUserStore _userStore;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        InMemoryUserStore userStore,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userStore = userStore;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public (bool Success, AuthResponseDto? Response) Register(
        RegisterRequestDto request)
    {
        var email = request.Email.Trim();

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Role = "Patient"
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        if (!_userStore.TryAdd(user))
        {
            return (false, null);
        }

        return (true, CreateResponse(user));
    }

    public (bool Success, AuthResponseDto? Response) Login(
        LoginRequestDto request)
    {
        var user = _userStore.FindByEmail(request.Email.Trim());

        if (user is null)
        {
            return (false, null);
        }

        var verification = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verification == PasswordVerificationResult.Failed)
        {
            return (false, null);
        }

        return (true, CreateResponse(user));
    }

    private AuthResponseDto CreateResponse(ApplicationUser user)
    {
        var token = _jwtTokenService.GenerateToken(user);

        return new AuthResponseDto
        {
            AccessToken = token.AccessToken,
            ExpiresAtUtc = token.ExpiresAtUtc,
            User = new AuthUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            }
        };
    }
}
