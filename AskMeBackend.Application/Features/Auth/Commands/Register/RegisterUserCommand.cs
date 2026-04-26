using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Auth;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Auth.Commands.Register
{
    public record RegisterUserCommand(string UserName, string Email, string Password)
     : IRequest<Result<RegisterUserResponseDto>>;
}
