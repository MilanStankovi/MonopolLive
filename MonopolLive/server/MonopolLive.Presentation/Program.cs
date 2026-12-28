using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MonopolLive.Application.Interfaces;
using MonopolLive.Application.Services;
using MonopolLive.Domain.Factories;
using MonopolLive.Domain.Repositories;
using MonopolLive.Infrastructure.Mapping;
using MonopolLive.Infrastructure.Persistence;
using MonopolLive.Infrastructure.Repositories;
using MonopolLive.Presentation;
using MonopolLive.Presentation.Security;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

// Baza
builder.Services.AddDbContext<MonopolDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Monopol")));
builder.Services.AddSingleton<IBoardFactory, ClassicBoardFactory>();
builder.Services.AddSingleton<GameMapper>();
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Prijava
builder.Services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();