using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using BankAccountManager.Application.Interfaces;
using BankAccountManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using BankAccountManager.Domain.Entities;
using BankAccountManager.Application.Services;

namespace BankAccountManager.Infrastructure.Repos
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _appDbContext;

        public UserRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
           return await _appDbContext.Users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _appDbContext.Users.FindAsync(id);
            
        }

        public async Task<User> AddUserAsync(User user)
        {
            await _appDbContext.Users.AddAsync(user);
            await _appDbContext.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateUserAsync(int id, string name, string email)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }
            else
            {
                user.Update(name, email);
                await _appDbContext.SaveChangesAsync();
                return true;
            }     
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }
            else
            {
                _appDbContext.Users.Remove(user);
                await _appDbContext.SaveChangesAsync();
                return true;
            }
        }
    }
}
