using AskMeBackend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Abstractions.Repositories
{
    public interface IUserRepository
    {
        IQueryable<AppUser> Query();
        Task<AppUser?> GetByIdAsync(string id);
        Task<AppUser?> GetByEmailAsync(string email);
        Task<AppUser?> GetByUsernameAsync(string username);
        Task<IdentityResult> CreateAsync(AppUser user,string password);

    }
}
