using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankAccountManager.Domain.Entities;
using BankAccountManager.Application.Interfaces;

namespace BankAccountManager.Application.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        //Get all users
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return users;
        }
        //Get user by id
        public async Task<User> GetUserbyIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);

            if (user == null)
            {
                throw new Exception("User not found");
            }
            return user;
        }
        //Add new user
        public async Task<User> AddUserAsync(string name, string email)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Name and email cannot be empty");
            }

            var user = await _userRepository.AddUserAsync(new User(name, email));
            return user;
        }
        //Update user
        public async Task<bool> UpdateUserAsync(int id, string name, string email)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            else
            {
                return await _userRepository.UpdateUserAsync(new User(name, email));
            }
        }
        //Delete user
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            return await _userRepository.DeleteUserAsync(id);
        }
    }
}
