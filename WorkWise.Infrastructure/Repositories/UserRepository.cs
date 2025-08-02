using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorkWise.Domain.Entities;
using WorkWise.Domain.Interfaces;
using WorkWise.Infrastructure.Persistence;

namespace WorkWise.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly WorkWiseDbContext _context;

        public UserRepository(WorkWiseDbContext context)
        {
            _context = context;
        }

        // public async Task AddAsync(User user)
        // {
        //     await _context.Users.AddAsync(user);
        //     await _context.SaveChangesAsync();
        // }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        // public async Task<IEnumerable<User>> GetAllAsync()
        // {
        //     return await _context.Users.ToListAsync();
        // }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            return user;
        }
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;

        }

    }
}