using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Identity.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery : IQuery<GetCurrentUserResponse>;
