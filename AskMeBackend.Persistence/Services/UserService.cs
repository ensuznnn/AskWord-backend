using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.DTOs.User;
using AskMeBackend.Domain.Entities;
using AskMeBackend.Application.Common.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AskMeBackend.Persistence.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<UserService> _logger;
        private readonly IUserContext _userContext;

        public UserService(UserManager<AppUser> userManager, IUserContext userContext, ILogger<UserService> logger)
        {
            _userManager = userManager;
            _userContext = userContext;
            _logger = logger;
        }

        public async Task<Result<CreateUserResponseDto>> CreateUserAsync(string userName, string email, string password)
        {
            var newUser = new AppUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = userName,
                Email = email
            };

            var result = await _userManager.CreateAsync(newUser, password);
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => Error.BadRequest(e.Description))
                    .ToList();
                return Result<CreateUserResponseDto>.Failure(errors);
            }

            _logger.LogInformation("User created: {User}", newUser.UserName);
            var response = new CreateUserResponseDto(newUser.Id, true, "You can login to your account now");
            return Result<CreateUserResponseDto>.Success(response, "User created");
        }

        public async Task<Result<PagedResult<UserDto>>> GetAllUsersAsync(int? page, int? size)
        {
            var (pageNumber, sizeNumber) = PaginationHelper.GetPagination(page, size);

            var query = _userManager.Users.AsNoTracking();

            var pagedResult = await query.ToPagedResultAsync(
                pageNumber,
                sizeNumber,
                u => new UserDto(u.Id!, u.Email!, u.UserName!)
            );

            return Result<PagedResult<UserDto>>.Success(pagedResult);
        }

        public async Task<Result<UserDto>> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result<UserDto>.Failure(Error.NotFound("User not found"));

            return Result<UserDto>.Success(new UserDto(user.Id!, user.Email!, user.UserName!));
        }

        public async Task<Result<UserDto>> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
                return Result<UserDto>.Failure(Error.NotFound("User not found"));

            return Result<UserDto>.Success(new UserDto(user.Id!, user.Email!, user.UserName!));
        }

        public async Task<Result<UserDto>> GetUserByUsernameAsync(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return Result<UserDto>.Failure(Error.NotFound("User not found"));

            return Result<UserDto>.Success(new UserDto(user.Id!, user.Email!, user.UserName!));
        }

        public async Task<Result<UserDto>> GetCurrentUserAsync()
        {

            var userIdResult = _userContext.GetUserId();
            if (!userIdResult.IsSuccess)
                return Result<UserDto>.Failure(Error.Unauthorized("User is not authenticated"));

            var currentUserId = userIdResult.Value;
            var user = await _userManager.FindByIdAsync(currentUserId!);
            if (user is null)
                return Result<UserDto>.Failure(Error.NotFound("User not found"));

            return Result<UserDto>.Success(new UserDto(user.Id!, user.Email!, user.UserName!));
        }

        public async Task<Result<UpdatePasswordResponseDto>> UpdatePasswordAsync(string userName, string resetToken, string newPassword)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
                return Result<UpdatePasswordResponseDto>.Failure(Error.NotFound("User not found"));

            var result = await _userManager.ResetPasswordAsync(user, resetToken, newPassword);
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(e => Error.BadRequest(e.Description))
                    .ToList();

                return Result<UpdatePasswordResponseDto>.Failure(errors);
            }

            return Result<UpdatePasswordResponseDto>.Success(
                new UpdatePasswordResponseDto(true, "Password updated successfully."),
                "Password updated"
            );
        }

        public async Task<Result<UserDto>> ValidateUserAsync(string userNameOrEmail, string password)
        {
            var user = await _userManager.FindByEmailAsync(userNameOrEmail)
                       ?? await _userManager.FindByNameAsync(userNameOrEmail);

            if (user is null || !await _userManager.CheckPasswordAsync(user, password))
                return Result<UserDto>.Failure(Error.Unauthorized("Invalid username or password"));

            return Result<UserDto>.Success(new UserDto(user.Id!, user.Email!, user.UserName!));
        }


    }
}