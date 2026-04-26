using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.Auth;
using MediatR;


namespace AskMeBackend.Application.Features.Auth.Commands.Login
{
    public record LoginCommand( string UserNameOrEmail, string Password) : IRequest<Result<LoginResponseDto>>;
}
