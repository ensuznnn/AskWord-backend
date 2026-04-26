namespace AskMeBackend.Application.Features.User.Commands.CreateUser
{
    using MediatR;
    using AskMeBackend.Application.Abstractions.Services;
    using AskMeBackend.Application.Common.Results;
    using AskMeBackend.Application.DTOs.User;
    using System.Threading;
    using System.Threading.Tasks;

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<CreateUserResponseDto>>
    {
        private readonly IUserService _userService;

        public CreateUserCommandHandler(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<Result<CreateUserResponseDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            return await _userService.CreateUserAsync(request.UserName, request.Email, request.Password);
        }
    }
}