using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.Features.User.Queries.GetUserByUsername
{
    public record GetUserByUsernameQuery(string UserName) : IRequest<Result<UserDto>>;
}