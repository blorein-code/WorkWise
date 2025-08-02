using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Domain.Entities;

namespace WorkWise.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(Guid id);
        // Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task DeleteAsync(Guid id);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
    }
}