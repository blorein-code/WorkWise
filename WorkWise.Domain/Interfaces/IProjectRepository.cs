using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Domain.Entities;

namespace WorkWise.Domain.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(Guid id);
        Task<Project> AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(Guid id);
    }
}