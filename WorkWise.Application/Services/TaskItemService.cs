using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Application.Services.Interfaces;
using WorkWise.Domain.Entities;
using WorkWise.Domain.Interfaces;

namespace WorkWise.Application.Services
{
    public class TaskItemService : ITaskItemService
    {
        private readonly ITaskItemRepository _taskItemRepository;

        public TaskItemService (ITaskItemRepository taskItemRepository)
        {
            _taskItemRepository = taskItemRepository;
        }
        public async Task<TaskItem> CreateAsync(TaskItem task)
        {
            task.Id = Guid.NewGuid();
            task.IsCompleted = false;
            return await _taskItemRepository.CreateAsync(task);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _taskItemRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return await _taskItemRepository.GetAllAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
          return await _taskItemRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(TaskItem item)
        {
            await _taskItemRepository.UpdateAsync(item);
        }
    }
}