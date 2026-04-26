using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.Features.User.Commands.ChangePassword;
using AskMeBackend.Application.User.Interfaces;
using MediatR;

public class ChangePasswordCommandHandler
    : IRequestHandler<ChangePasswordCommand, Result<string>>
{
    private readonly IUserProfileService _userProfileService;

    public ChangePasswordCommandHandler(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    public async Task<Result<string>> Handle(
        ChangePasswordCommand request,
        CancellationToken cancellationToken)
    {
        return await _userProfileService.ChangePasswordAsync(
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);
    }
}