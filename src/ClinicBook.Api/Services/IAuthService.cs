using ClinicBook.Api.DTOs.Auth;

namespace ClinicBook.Api.Services;

public interface IAuthService
{
    (bool Success, AuthResponseDto? Response) Register(
        RegisterRequestDto request);

    (bool Success, AuthResponseDto? Response) Login(
        LoginRequestDto request);
}
