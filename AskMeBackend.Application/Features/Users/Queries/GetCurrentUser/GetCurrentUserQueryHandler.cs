namespace AskMeBackend.Application.Features.User.Queries.GetCurrentUser
{
    using MediatR;
    using AskMeBackend.Application.Abstractions.Services;
    using AskMeBackend.Application.Common.Results;
    using AskMeBackend.Application.DTOs.User;
    using System.Threading;
    using System.Threading.Tasks;

    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
    {
        private readonly IUserService _userService;

        public GetCurrentUserQueryHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            return await _userService.GetCurrentUserAsync();
        }
    }
}