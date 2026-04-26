using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Auth;

using AskMeBackend.Application.Features.User.Commands.CreateUser;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Auth.Commands.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<RegisterUserResponseDto>>
    {
        private readonly IAuthService _authService;

        public RegisterUserCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Result<RegisterUserResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            return await _authService.RegisterAsync(request.UserName, request.Email, request.Password,cancellationToken);
        }
    }
}
