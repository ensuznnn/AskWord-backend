using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Auth.Commands.ForgotPassword
{
    public class ForgotPasswordCommandHandler: IRequestHandler<ForgotPasswordCommand,Result<string>>
    {
        private readonly IAuthService _authService;

        public ForgotPasswordCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Result<string>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            return await _authService.ForgotPasswordAsync(request.Email,cancellationToken);
        }
    }
}
