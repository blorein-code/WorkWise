using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Domain.Entities;

namespace WorkWise.Application.Services.Interfaces
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetAllProjectsAsync();
        Task<Project> GetProjectByIdAsync(Guid id);
        Task AddProjectAsync(Project project);
        Task UpdateProjectAsync(Project project);
        Task DeleteProjectAsync(Guid id);
         
    }
}