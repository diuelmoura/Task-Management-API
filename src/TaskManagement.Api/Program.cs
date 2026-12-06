using TaskManagement.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Retrieve the database connection string.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string was not found.");

// Resolve the database path relative to the application directory.
var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);

sqliteConnection.DataSource = Path.Combine(
    builder.Environment.ContentRootPath,
    sqliteConnection.DataSource);

// Register the task service.
builder.Services.AddScoped<ITaskService, TaskService>();

// Register the database context with SQLite.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(sqliteConnection.ConnectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Configure Swagger UI using the native OpenAPI document.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Task Management API v1");

        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Task Management API";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
