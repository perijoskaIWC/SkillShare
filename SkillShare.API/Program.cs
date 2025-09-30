using SkillShare.API.Repositories.Interfaces;
using SkillShare.API.Repositories.Implementations;
using SkillShare.API.Services.Interfaces;
using SkillShare.API.Services.Implementations;
using SkillShare.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Application services registration
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddSingleton<ISkillRepository, InMemorySkillRepository>();
builder.Services.AddScoped<ISkillService, SkillService>();

// Endorsement services
builder.Services.AddSingleton<IEndorsementRepository, InMemoryEndorsementRepository>();
builder.Services.AddScoped<IEndorsementService, EndorsementService>();

// Learning Path services
builder.Services.AddSingleton<ILearningPathRepository, InMemoryLearningPathRepository>();
builder.Services.AddScoped<ILearningPathService, LearningPathService>();

// Middleware
builder.Services.AddSingleton<ErrorHandlingMiddleware>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<ErrorHandlingMiddleware>();

app.MapControllers();

app.Run();
