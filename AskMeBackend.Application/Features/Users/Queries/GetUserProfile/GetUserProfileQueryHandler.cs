using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Application.Features.Users.Queries.GetUserProfile;
using AskMeBackend.Application.User.Interfaces;
using MediatR;

public class GetUserProfileQueryHandler
    : IRequestHandler<GetUserProfileQuery, Result<UserProfileDto>>
{
    private readonly IUserProfileService _userProfileService;

    public GetUserProfileQueryHandler(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    public async Task<Result<UserProfileDto>> Handle(GetUserProfileQuery request,CancellationToken cancellationToken)
    {
        return await _userProfileService.GetUserProfileAsync(cancellationToken);
    }
}