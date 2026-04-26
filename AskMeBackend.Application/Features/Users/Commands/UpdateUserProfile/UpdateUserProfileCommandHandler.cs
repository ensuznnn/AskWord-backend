using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Features.Users.Commands.UpdateUserProfile;
using AskMeBackend.Application.User.Interfaces;
using MediatR;

public class UpdateUserProfileCommandHandler
    : IRequestHandler<UpdateUserProfileCommand, Result<UserProfileDto>>
{
    private readonly IUserProfileService _userProfileService;

    public UpdateUserProfileCommandHandler(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    public async Task<Result<UserProfileDto>> Handle(UpdateUserProfileCommand request,CancellationToken cancellationToken)
    {
        return await _userProfileService.UpdateUserProfileAsync(request.Dto,cancellationToken);
    }
}