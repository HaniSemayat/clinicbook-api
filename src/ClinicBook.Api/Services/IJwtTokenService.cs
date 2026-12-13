using ClinicBook.Api.Models;

namespace ClinicBook.Api.Services;

public interface IJwtTokenService
{
    (string AccessToken, DateTime ExpiresAtUtc) GenerateToken(
        ApplicationUser user);
}
