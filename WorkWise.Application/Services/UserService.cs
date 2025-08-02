using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Application.Services.Interfaces;
using WorkWise.Domain.Entities;
using WorkWise.Domain.Interfaces;

namespace WorkWise.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        // public async Task AddUserAsync(User user)
        // {
        //     await _userRepository.AddAsync(user);
        // }

        public async Task DeleteUserAsync(Guid id)
        {
            await _userRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }

        public async Task UpdateUserAsync(User user)
        {
            await _userRepository.UpdateAsync(user);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            user.Id = Guid.NewGuid(); 
           return await _userRepository.CreateAsync(user);
        }
    }
}