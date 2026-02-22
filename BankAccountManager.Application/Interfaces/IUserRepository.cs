using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccountManager.Domain.Entities;

namespace BankAccountManager.Application.Interfaces
{
    public interface IUserRepository
    {
        //Get all users
        Task<IEnumerable<User>> GetAllUsersAsync();

        //Get user by id
        Task<User> GetUserByIdAsync(int id);

        //Add new user
        Task<User> AddUserAsync(User user);

        //Update user
        Task<bool> UpdateUserAsync(User user);

        //Delete user
        Task<bool> DeleteUserAsync(int id);
    }
}
