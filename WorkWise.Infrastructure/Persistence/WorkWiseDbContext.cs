using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkWise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace WorkWise.Infrastructure.Persistence
{
    public class WorkWiseDbContext : DbContext
    {
        public WorkWiseDbContext(DbContextOptions<WorkWiseDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } // User.cs
        public DbSet<Project> Projects{ get; set; } //Project.cs
        public DbSet<TaskItem> TaskItems{ get; set; } //TaskItem.cs
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasPostgresExtension("uuid-ossp");
            // User tablosunda Id sütununu uuid olarak ayarla ve default olarak uuid_generate_v4() kullan
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasColumnType("uuid")
                    .HasDefaultValueSql("uuid_generate_v4()");
            });
            modelBuilder.Entity<Project>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasColumnType("uuid")
                    .HasDefaultValueSql("uuid_generate_v4()");
            });
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.Property(e => e.Id)
                    .HasColumnType("uuid")
                    .HasDefaultValueSql("uuid_generate_v4()");
            });
        }
    }
}