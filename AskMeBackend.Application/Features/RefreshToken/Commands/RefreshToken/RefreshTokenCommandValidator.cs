using FluentValidation;
using Microsoft.AspNetCore.Http;
using AskMeBackend.Application.Features.RefreshToken.Commands.RefreshToken;

public class RefreshTokenCommandValidator
    : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator(IHttpContextAccessor httpContextAccessor)
    {
        RuleFor(x => x)
            .Must(_ =>
            {
                var ctx = httpContextAccessor.HttpContext;
                if (ctx == null) return false;

                return ctx.Request.Cookies.ContainsKey("refreshToken");
            })
            .WithMessage("Refresh token cookie is missing");

        RuleFor(x => x)
            .Must(_ =>
            {
                var ctx = httpContextAccessor.HttpContext;
                var token = ctx?.Request.Cookies["refreshToken"];

                return !string.IsNullOrWhiteSpace(token);
            })
            .WithMessage("Refresh token is empty");

        RuleFor(x => x)
            .Must(_ =>
            {
                var ctx = httpContextAccessor.HttpContext;
                var token = ctx?.Request.Cookies["refreshToken"];

                if (string.IsNullOrEmpty(token))
                    return false;

                return token.Length >= 32; 
            })
            .WithMessage("Invalid token format");

    }
}