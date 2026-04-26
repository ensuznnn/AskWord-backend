using AskMeBackend.Application.DTOs.Auth;
using AskMeBackend.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using AskMeBackend.Application.Features.Auth.Commands.Login;
using AskMeBackend.Application.Features.Auth.Commands.Logout;
using AskMeBackend.Application.Features.Auth.Commands.Register;
using AskMeBackend.Application.Features.Auth.Commands.ForgotPassword;
using AskMeBackend.Application.Features.Auth.Commands.ResetPassword;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<Result<LoginResponseDto>> Login([FromBody] LoginCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("logout")]
    public async Task<Result> Logout()
    {
        return await _mediator.Send(new LogoutCommand());
    }

    [HttpPost("register")]
    public async Task<Result<RegisterUserResponseDto>> Register(
        [FromBody] RegisterUserCommand command,
        CancellationToken cancellationToken)
    {
        return await _mediator.Send(command, cancellationToken);
    }

    [HttpPost("forgot-password")]
    public async Task<Result<string>> ForgotPassword(
        [FromBody] ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        return await _mediator.Send(command, cancellationToken);
    }

    [HttpPost("reset-password")]
    public async Task<Result<string>> ResetPassword(
        [FromBody] ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        return await _mediator.Send(command, cancellationToken);
    }
}