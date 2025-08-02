using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Application.Services.Interfaces;
using WorkWise.Domain.Entities;
using WorkWise.Domain.Interfaces;

namespace WorkWise.Application.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly IUserRepository _userRepository;

        public ProjectService(IProjectRepository projectRepository, IUserRepository userRepository)
        {
            _projectRepository = projectRepository;
            _userRepository = userRepository;
        }
        public async Task AddProjectAsync(Project project)
        {
            var owner = await _userRepository.GetByIdAsync(project.OwnerId);
            if (owner == null)
                throw new Exception("Owner Bulunamadı");

            project.Owner = owner; 
            project.CreatedAt = DateTime.UtcNow;
            project.Id = Guid.NewGuid();
            await _projectRepository.AddAsync(project);
        }

        public async Task DeleteProjectAsync(Guid id)
        {
            await _projectRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _projectRepository.GetAllAsync();
        }

        public async Task<Project> GetProjectByIdAsync(Guid id)
        {
            return await _projectRepository.GetByIdAsync(id);
        }

        public async Task UpdateProjectAsync(Project project)
        {
            await _projectRepository.UpdateAsync(project);
        }
    }
}