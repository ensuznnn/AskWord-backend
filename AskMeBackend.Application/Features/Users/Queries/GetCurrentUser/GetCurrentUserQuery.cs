namespace AskMeBackend.Application.Features.User.Queries.GetCurrentUser
{
    using MediatR;
    using AskMeBackend.Application.Common.Results;
    using AskMeBackend.Application.DTOs.User;

    public record GetCurrentUserQuery() : IRequest<Result<UserDto>>;
}