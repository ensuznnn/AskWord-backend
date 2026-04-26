using MediatR;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;

namespace AskMeBackend.Application.Features.User.Commands.ChangePassword
{
    public record ChangePasswordCommand(string CurrentPassword, string NewPassword) : IRequest<Result<string>>;
}