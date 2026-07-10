using MyApp.Application.Common.Interfaces;
using MyApp.Domain.Identity;

namespace MyApp.Infrastructure.Identity;

public sealed class JwtTokenGenerator(JwtTokenService jwtTokenService) : IJwtTokenGenerator
{
    public Task<string> GenerateTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default) =>
        jwtTokenService.GenerateTokenAsync(user, cancellationToken);
}
