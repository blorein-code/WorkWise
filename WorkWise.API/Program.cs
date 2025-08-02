using Microsoft.EntityFrameworkCore;
using WorkWise.Application.Services.Interfaces;
using WorkWise.Application.Services;
using WorkWise.Domain.Interfaces;
using WorkWise.Infrastructure.Repositories;
using WorkWise.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL DbContext
builder.Services.AddDbContext<WorkWiseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controller servisi
builder.Services.AddControllers();

// Swagger servisi
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "WorkWise API's",
        Version = "v1"
    });
});

// Scoped servis kayıtları (Dependency Injection)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskItemService, TaskItemService>();


builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();


var app = builder.Build();

// Swagger UI (Sadece geliştirme ortamı)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
    });
}

// (Opsiyonel Test)
app.MapGet("/hello", () => "Ben bu işi yaparım!");

// Controller route'ları
app.MapControllers();

app.Run();