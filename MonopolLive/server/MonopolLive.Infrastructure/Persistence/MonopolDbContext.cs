using Microsoft.EntityFrameworkCore;
using MonopolLive.Infrastructure.Entities;

namespace MonopolLive.Infrastructure.Persistence;

public class MonopolDbContext(DbContextOptions<MonopolDbContext> options) : DbContext(options)
{
    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<GameEntity> Games => Set<GameEntity>();
    public DbSet<MoveEntity> Moves => Set<MoveEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>(user =>
        {
            user.HasIndex(u => u.UserName).IsUnique();
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<GameEntity>(game =>
        {
            game.Property(g => g.Id).ValueGeneratedNever();
            game.Property(g => g.Version).IsConcurrencyToken();
            game.HasMany(g => g.Players).WithOne().HasForeignKey(p => p.GameId);
            game.HasMany(g => g.Spectators).WithOne().HasForeignKey(s => s.GameId);
            game.HasMany(g => g.Properties).WithOne().HasForeignKey(p => p.GameId);
            game.HasMany(g => g.Cards).WithOne().HasForeignKey(c => c.GameId);
        });

        modelBuilder.Entity<GamePlayerEntity>(player =>
        {
            player.ToTable("GamePlayers").HasKey(p => new { p.GameId, p.UserId });
            player.HasOne<UserEntity>().WithMany().HasForeignKey(p => p.UserId);
        });

        modelBuilder.Entity<GameSpectatorEntity>(spectator =>
        {
            spectator.ToTable("GameSpectators").HasKey(s => new { s.GameId, s.UserId });
            spectator.HasOne<UserEntity>().WithMany().HasForeignKey(s => s.UserId);
        });

        modelBuilder.Entity<PropertyStateEntity>()
            .ToTable("PropertyStates").HasKey(p => new { p.GameId, p.SpaceIndex });

        modelBuilder.Entity<GameCardEntity>()
            .ToTable("GameCards").HasKey(c => new { c.GameId, c.CardCode });

        modelBuilder.Entity<MoveEntity>(move =>
        {
            move.HasIndex(m => new { m.GameId, m.Sequence }).IsUnique();
            move.HasOne<GameEntity>().WithMany().HasForeignKey(m => m.GameId);
        });
    }
}