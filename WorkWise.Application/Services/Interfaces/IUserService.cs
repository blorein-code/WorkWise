using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Domain.Entities;

namespace WorkWise.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(Guid id);
        // Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task<User> CreateUserAsync(User user);
        Task DeleteUserAsync(Guid id);
    }
}