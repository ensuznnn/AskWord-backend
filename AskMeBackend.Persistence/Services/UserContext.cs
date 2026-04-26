using AskMeBackend.Application.Abstractions.Services;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using AskMeBackend.Application.Common.Results;

namespace AskMeBackend.Persistence.Services
{
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Result<string> GetUserId()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context?.User == null)
                return Result<string>.Failure(Error.Unauthorized("No active HTTP context"));

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Result<string>.Failure(Error.Unauthorized("User not authenticated"));

            return Result<string>.Success(userId);
        }

        public Result<string> GetRefreshToken()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context?.Request?.Cookies == null)
                return Result<string>.Failure(Error.Unauthorized("No request context"));

            if (!context.Request.Cookies.TryGetValue("refreshToken", out var refreshToken) || string.IsNullOrEmpty(refreshToken))
                return Result<string>.Failure(Error.Unauthorized("Refresh token not found"));

            return Result<string>.Success(refreshToken);
        }
    }
}