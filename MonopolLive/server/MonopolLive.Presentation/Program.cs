using Microsoft.EntityFrameworkCore;
using MonopolLive.Infrastructure.Persistence;
using MonopolLive.Domain.Factories;
using MonopolLive.Domain.Repositories;
using MonopolLive.Infrastructure.Mapping;
using MonopolLive.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<MonopolDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Monopol")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IBoardFactory, ClassicBoardFactory>();
builder.Services.AddSingleton<GameMapper>();
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
