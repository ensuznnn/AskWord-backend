using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Features.User.Commands.ChangePassword;
using AskMeBackend.Application.Features.Users.Commands.UpdateUserProfile;
using AskMeBackend.Application.Features.Users.Queries.GetUserProfile;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/user-profile")]
public class UserProfileController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<Result<UserProfileDto>> GetProfile()
    {
        return await _mediator.Send(new GetUserProfileQuery());
    }

    [HttpPut]
    public async Task<Result<UserProfileDto>> UpdateProfile([FromBody] UpdateUserProfileCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPost("change-password")]
    public async Task<Result<string>> ChangePassword([FromBody] ChangePasswordCommand command)
    {
        return await _mediator.Send(command);
    }
}