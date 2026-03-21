using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Services;
using TaskManagementApi.TaskTypes;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Task type definitions (add new task types here)
builder.Services.AddSingleton<ITaskTypeDefinition, ProcurementTaskDefinition>();
builder.Services.AddSingleton<ITaskTypeDefinition, DevelopmentTaskDefinition>();
builder.Services.AddSingleton<ITaskTypeDefinition, HiringTaskDefinition>();
builder.Services.AddSingleton<TaskTypeRegistry>();

// Services
builder.Services.AddScoped<ITaskService, TaskService>();

// CORS for React dev server
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Auto-apply migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();
