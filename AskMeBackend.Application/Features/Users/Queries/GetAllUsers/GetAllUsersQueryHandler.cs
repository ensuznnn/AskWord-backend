using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.User.Queries.GetAllUsers
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<PagedResult<UserDto>>>
    {
        private readonly IUserService _userService;
        public GetAllUsersQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<PagedResult<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _userService.GetAllUsersAsync(request.Page, request.Size);
        }
    }
}