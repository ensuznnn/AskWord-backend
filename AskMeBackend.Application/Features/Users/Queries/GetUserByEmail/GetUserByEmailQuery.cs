using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.Features.User.Queries.GetUserByEmail
{
    public record GetUserByEmailQuery(string Email) : IRequest<Result<UserDto>>;

}