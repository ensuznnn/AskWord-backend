using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Application.Abstractions.Services;
using AskMeBackend.Application.Abstractions.Token;
using AskMeBackend.Application.Common.Behaviors;
using AskMeBackend.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AskMeBackend.Infrastructure.Services.Token;
using AskMeBackend.Application.Abstractions.UnitOfWork;
using AskMeBackend.Application.Common.Interfaces;
using System.Reflection;
using AskMeBackend.Application.User.Interfaces;
using AskMeBackend.Persistence.Contexts;
using AskMeBackend.Persistence.Services;
using AskMeBackend.Persistence;
using AskMeBackend.Persistence.Repositories;
using AskMeBackend.Application.Email;
using AskMeBackend.Infrastructure.Email;
using FluentValidation;


namespace AskMeBackend.API.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            var identityBuilder = services.AddIdentityCore<AppUser>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders(); 

            identityBuilder.AddRoles<IdentityRole>();
            identityBuilder.AddEntityFrameworkStores<AppDbContext>();

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserProfileService, UserProfileService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IWordService, WordService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<ITokenHandler, TokenHandler>();
            services.AddScoped<ICommentRankingService, CommentRankingService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddSingleton<IEmailQueue, EmailQueue>();
            services.AddHostedService<EmailBackgroundService>();
            services.AddHttpContextAccessor();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IWordReadRepository, WordReadRepository>();
            services.AddScoped<IWordWriteRepository, WordWriteRepository>();

            services.AddScoped<ICommentReadRepository, CommentReadRepository>();
            services.AddScoped<ICommentWriteRepository, CommentWriteRepository>();

            services.AddScoped<ICommentStatsReadRepository, CommentStatsReadRepository>();
            services.AddScoped<ICommentStatsWriteRepository, CommentStatsWriteRepository>();

            services.AddScoped<INotificationReadRepository, NotificationReadRepository>();
            services.AddScoped<INotificationWriteRepository, NotificationWriteRepository>();

            services.AddMediatR(Assembly.Load("AskMeBackend.Application"));
            services.AddValidatorsFromAssembly(Assembly.Load("AskMeBackend.Application"));

            services.AddValidatorsFromAssembly(typeof(CreateWordCommandValidator).Assembly);


            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DomainExceptionBehavior<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());

            return services;
        }
    }
}