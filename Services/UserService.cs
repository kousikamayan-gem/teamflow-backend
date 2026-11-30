using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using TeamFlowWeb.DTOs;
using TeamFlowWeb.Models;
using Microsoft.EntityFrameworkCore;
namespace TeamFlowWeb.Services
{
    public class UserService : IUserService
    {
        // private readonly UserStore _userStore;
        private readonly ApplicationDbContext _dbContext;
        private readonly IPasswordHasher<User> _passwordHasher;
        public UserService(ApplicationDbContext dbContext, IPasswordHasher<User> passwordHasher)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
        }
        public async Task<User?> RegisterUserService(User user, string password)
        {
            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            if(existingUser != null)
            {
                return null;
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, password);
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return user;
        }
        public async Task<User?> Login(string email, string password)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            if(user == null)
            {
                return null;
            }
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if(result == PasswordVerificationResult.Failed)
            {
                return null;
            }
            return user;
        }

        public async Task<List<UserDropdownDTO>> GetAllUsersNameService()
        {
            var user = await _dbContext.Users.Select( u => new UserDropdownDTO
            {
                Id = u.Id,
                UserName = u.Name
            }).ToListAsync();
            return user;
        }
    }
}
