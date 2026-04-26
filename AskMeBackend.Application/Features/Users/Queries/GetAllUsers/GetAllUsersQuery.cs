using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.Features.User.Queries.GetAllUsers
{
    public record GetAllUsersQuery(int? Page, int? Size) : IRequest<Result<PagedResult<UserDto>>>;
}