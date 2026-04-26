namespace AskMeBackend.Application.Features.User.Commands.CreateUser
{
    using MediatR;
    using AskMeBackend.Application.Common.Results;
    using AskMeBackend.Application.DTOs.User;

    public record CreateUserCommand(string UserName, string Email, string Password)
     : IRequest<Result<CreateUserResponseDto>>;
}