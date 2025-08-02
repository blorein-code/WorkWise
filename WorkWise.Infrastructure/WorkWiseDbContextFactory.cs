using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using WorkWise.Infrastructure.Persistence;

namespace WorkWise.Infrastructure
{
    public class WorkWiseDbContextFactory : IDesignTimeDbContextFactory<WorkWiseDbContext>
    {
        public WorkWiseDbContext CreateDbContext(string[] args)
        {   
            var optionsBuilder = new DbContextOptionsBuilder<WorkWiseDbContext>();

            // Buradaki connection string'i kendi veritabanı ayarlarına göre güncelle
            var connectionString = "Host=localhost;Port=5432;Database=workwise_db;Username=postgres;Password=theo";
            optionsBuilder.UseNpgsql(connectionString);

            return new WorkWiseDbContext(optionsBuilder.Options);
        }
    }
}