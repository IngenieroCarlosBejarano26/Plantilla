using MyApp.Domain.Identity;

namespace MyApp.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    Task<string> GenerateTokenAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}
