using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.Features.User.Queries.GetUserById
{
    public record GetUserByIdQuery(string Id) : IRequest<Result<UserDto>>;
}