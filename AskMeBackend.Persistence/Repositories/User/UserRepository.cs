using AskMeBackend.Application.Abstractions.Repositories;
using AskMeBackend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Persistence.Repositories.User
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<AppUser> _userManager;

        public UserRepository(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public Task<IdentityResult> CreateAsync(AppUser user, string password) =>
            _userManager.CreateAsync(user, password);
        

        public async Task<AppUser?> GetByEmailAsync(string email) =>
            await _userManager.FindByEmailAsync(email);    
        

        public async Task<AppUser?> GetByIdAsync(string id) =>
            await _userManager.FindByIdAsync(id);
        

        public async Task<AppUser?> GetByUsernameAsync(string username) => 
            await _userManager.FindByNameAsync(username);    
        

        public IQueryable<AppUser> Query() => 
            _userManager.Users;
       
    }
}
