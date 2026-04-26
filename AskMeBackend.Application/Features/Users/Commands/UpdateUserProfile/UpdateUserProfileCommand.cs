using AskMeBackend.Application.Common.Results;
using AskMeBackend.Application.DTOs.User;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Features.Users.Commands.UpdateUserProfile
{
    public record UpdateUserProfileCommand(UpdateUserProfileDto Dto) : IRequest<Result<UserProfileDto>>;
}
