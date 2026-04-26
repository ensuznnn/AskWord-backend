using MediatR;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using System.Threading;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.User.Queries.GetUserByUsername
{
    public class GetUserByUsernameQueryHandler : IRequestHandler<GetUserByUsernameQuery, Result<UserDto>>
    {
        private readonly IUserService _userService;
        public GetUserByUsernameQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<UserDto>> Handle(GetUserByUsernameQuery request, CancellationToken cancellationToken)
        {
            return await _userService.GetUserByUsernameAsync(request.UserName);
        }
    }
}