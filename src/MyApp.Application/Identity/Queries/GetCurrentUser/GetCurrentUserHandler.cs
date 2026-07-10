using MyApp.Application.Common.Interfaces;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Identity.Queries.GetCurrentUser;

public sealed class GetCurrentUserHandler(ICurrentUserService currentUserService)
    : IQueryHandler<GetCurrentUserQuery, GetCurrentUserResponse>
{
    public Task<Result<GetCurrentUserResponse>> HandleAsync(
        GetCurrentUserQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!currentUserService.IsAuthenticated)
            return Task.FromResult(Result.Failure<GetCurrentUserResponse>(Error.Unauthorized()));

        Guid? id = Guid.TryParse(currentUserService.UserId, out Guid parsed) ? parsed : null;

        return Task.FromResult(Result.Success(new GetCurrentUserResponse(
            id,
            currentUserService.UserName,
            true,
            currentUserService.Roles.ToList())));
    }
}
