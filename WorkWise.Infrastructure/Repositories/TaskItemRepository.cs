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
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly WorkWiseDbContext _context;
        public TaskItemRepository(WorkWiseDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
           return await _context.TaskItems.ToListAsync();
        }
        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
           return await _context.TaskItems.FindAsync(id);
           
        }
        public async Task<TaskItem> CreateAsync(TaskItem taskItem)
        {
            _context.TaskItems.Add(taskItem);
            await _context.SaveChangesAsync();
            return taskItem;
        }

        public async Task DeleteAsync(Guid id)
        {
            var task = await _context.TaskItems.FindAsync(id);
            if (task != null)
            {
                _context.TaskItems.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(TaskItem taskItem)
        {
            _context.TaskItems.Update(taskItem);
            await _context.SaveChangesAsync();
        }
    }
}