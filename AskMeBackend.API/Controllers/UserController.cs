using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using AskMeBackend.Application.Features.User.Commands.CreateUser;
using AskMeBackend.Application.Features.User.Queries.GetAllUsers;
using AskMeBackend.Application.Features.User.Queries.GetCurrentUser;
using AskMeBackend.Application.Features.User.Queries.GetUserByEmail;
using AskMeBackend.Application.Features.User.Queries.GetUserById;
using AskMeBackend.Application.Features.User.Queries.GetUserByUsername;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<Result<CreateUserResponseDto>> CreateUser(
        [FromBody] CreateUserCommand command)
    {
        return await _mediator.Send(command);
    }


    [HttpGet("current")]
    public async Task<Result<UserDto>> GetCurrentUser()
    {
        return await _mediator.Send(new GetCurrentUserQuery());
    }


}