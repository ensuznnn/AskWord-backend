using AskMeBackend.Application.Common.Results;
using MediatR;

namespace AskMeBackend.Application.Features.Auth.Commands.Logout
{
    public record LogoutCommand() : IRequest<Result>;
}
