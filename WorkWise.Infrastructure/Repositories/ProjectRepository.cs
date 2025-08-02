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
    public class ProjectRepository : IProjectRepository
    {
        private readonly WorkWiseDbContext _context;

        public ProjectRepository(WorkWiseDbContext context)
        {
            _context = context;
        }
        public async Task<Project> AddAsync(Project project)
        {
            _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task DeleteAsync(Guid id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
           return await _context.Projects.ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(Guid id)
        {
            return await _context.Projects
                    .Include(p => p.Owner)
                    .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();

        }
    }
}