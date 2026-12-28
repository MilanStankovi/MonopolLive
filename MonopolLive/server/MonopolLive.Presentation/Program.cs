using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MonopolLive.Application.Interfaces;
using MonopolLive.Application.Locking;
using MonopolLive.Application.Services;
using MonopolLive.Application.Views;
using MonopolLive.Domain.Factories;
using MonopolLive.Domain.Repositories;
using MonopolLive.Infrastructure.Mapping;
using MonopolLive.Infrastructure.Messaging;
using MonopolLive.Infrastructure.Persistence;
using MonopolLive.Infrastructure.Repositories;
using MonopolLive.Presentation;
using MonopolLive.Presentation.Hubs;
using MonopolLive.Presentation.Security;
using Scalar.AspNetCore;
 
var builder = WebApplication.CreateBuilder(args);
 
builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecurityTransformer>());
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();
 
// Baza
builder.Services.AddDbContext<MonopolDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Monopol")));
builder.Services.AddSingleton<IBoardFactory, ClassicBoardFactory>();
builder.Services.AddSingleton<GameMapper>();
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
 
// RabbitMQ
builder.Services.AddSingleton(services => new EventBus(
    builder.Configuration.GetConnectionString("RabbitMq")!,
    services.GetRequiredService<ILogger<EventBus>>()));
builder.Services.AddSingleton<IEventBus>(services => services.GetRequiredService<EventBus>());
 
// Partija
builder.Services.AddSingleton<SessionLockManager>();
builder.Services.AddSingleton<ViewProjection>();
builder.Services.AddScoped<GameService>();
builder.Services.AddSingleton<ConnectionTracker>();
builder.Services.AddSignalR(options => options.AddFilter<DomainExceptionFilter>());
 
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
        // WebSocket iz browsera ne može da pošalje zaglavlje, pa token stiže u adresi.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Path.StartsWithSegments("/hubs"))
                    context.Token = context.Request.Query["access_token"];
                return Task.CompletedTask;
            }
        };
    });
 
var app = builder.Build();
 
await app.Services.GetRequiredService<EventBus>().ConnectAsync();
 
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
app.MapHub<GameHub>("/hubs/game");
 
app.Run();
 