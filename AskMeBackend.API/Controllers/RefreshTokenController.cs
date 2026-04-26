using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Features.RefreshToken.Commands.RefreshToken;
using AskMeBackend.Application.Features.RefreshToken.Commands.SaveRefreshToken;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth/refresh-token")]
public class RefreshTokenController : ControllerBase
{
    private readonly IMediator _mediator;

    public RefreshTokenController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<RefreshTokenResponseDto>), 200)]
    [ProducesResponseType(401)]
    public async Task<Result<RefreshTokenResponseDto>> Refresh()
    {
        return await _mediator.Send(new RefreshTokenCommand());
    }
}