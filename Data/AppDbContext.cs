using Microsoft.EntityFrameworkCore;
using VideoGameAPI.Models.Entities;
using Npgsql;

namespace VideoGameAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Game> Games { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    public DbSet<Platform> Platforms { get; set; }
    public DbSet<GamePublisher> GamePublishers { get; set; }
    public DbSet<GamePlatform> GamePlatforms { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<RegionSale> RegionSales { get; set; }
    public DbSet<User> Users { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Указываем схему video_games для всех таблиц
        modelBuilder.HasDefaultSchema("video_games");
        
        // Genre configuration
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("genre");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("genre_name").HasMaxLength(50);
        });
        
        // Publisher configuration
        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.ToTable("publisher");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("publisher_name").HasMaxLength(100);
        });
        
        // Platform configuration
        modelBuilder.Entity<Platform>(entity =>
        {
            entity.ToTable("platform");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("platform_name").HasMaxLength(50);
        });
        
        // Region configuration
        modelBuilder.Entity<Region>(entity =>
        {
            entity.ToTable("region");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("region_name").HasMaxLength(50);
        });
        
        // Game configuration
        modelBuilder.Entity<Game>(entity =>
        {
            entity.ToTable("game");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("game_name").HasMaxLength(200);
            entity.Property(e => e.GenreId).HasColumnName("genre_id");
            
            // Связь с Genre
            entity.HasOne(e => e.Genre)
                .WithMany(g => g.Games)
                .HasForeignKey(e => e.GenreId)
                .HasConstraintName("fk_gm_gen")
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // GamePublisher configuration
        modelBuilder.Entity<GamePublisher>(entity =>
        {
            entity.ToTable("game_publisher");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.PublisherId).HasColumnName("publisher_id");
            
            entity.HasOne(e => e.Game)
                .WithMany(g => g.GamePublishers)
                .HasForeignKey(e => e.GameId)
                .HasConstraintName("fk_gpu_gam")
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Publisher)
                .WithMany(p => p.GamePublishers)
                .HasForeignKey(e => e.PublisherId)
                .HasConstraintName("fk_gpu_pub")
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // GamePlatform configuration
        modelBuilder.Entity<GamePlatform>(entity =>
        {
            entity.ToTable("game_platform");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GamePublisherId).HasColumnName("game_publisher_id");
            entity.Property(e => e.PlatformId).HasColumnName("platform_id");
            entity.Property(e => e.ReleaseYear).HasColumnName("release_year");
            
            entity.HasOne(e => e.GamePublisher)
                .WithMany(gp => gp.GamePlatforms)
                .HasForeignKey(e => e.GamePublisherId)
                .HasConstraintName("fk_gpl_gp")
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Platform)
                .WithMany(p => p.GamePlatforms)
                .HasForeignKey(e => e.PlatformId)
                .HasConstraintName("fk_gpl_pla")
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // RegionSale configuration
        modelBuilder.Entity<RegionSale>(entity =>
        {
            entity.ToTable("region_sales");
            entity.HasKey(e => new { e.RegionId, e.GamePlatformId });
            entity.Property(e => e.RegionId).HasColumnName("region_id");
            entity.Property(e => e.GamePlatformId).HasColumnName("game_platform_id");
            entity.Property(e => e.NumSales).HasColumnName("num_sales");
            
            entity.HasOne(e => e.Region)
                .WithMany(r => r.RegionSales)
                .HasForeignKey(e => e.RegionId)
                .HasConstraintName("fk_rs_reg")
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.GamePlatform)
                .WithMany(gp => gp.RegionSales)
                .HasForeignKey(e => e.GamePlatformId)
                .HasConstraintName("fk_rs_gp")
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(e => e.Username).HasColumnName("username").HasMaxLength(50);
            entity.Property(e => e.Password).HasColumnName("password").HasMaxLength(255);
            entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(20);
            entity.HasIndex(e => e.Username).IsUnique();
        });
    }
    
    public async Task SeedFromSqlFilesAsync()
    {
        try
        {
            // Проверяем, есть ли уже данные
            var hasGames = await Games.AnyAsync();
            if (hasGames)
            {
                Console.WriteLine($"Database already seeded. Found {await Games.CountAsync()} games.");
                return;
            }
            
            Console.WriteLine("Starting database seeding...");
            
            var seedPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data/SeedData");
            
            if (!Directory.Exists(seedPath))
            {
                Console.WriteLine($"Seed data directory not found: {seedPath}");
                return;
            }
            
            var connectionString = Database.GetConnectionString();
            
            using (var connection = new NpgsqlConnection(connectionString))
            {
                await connection.OpenAsync();
                
                // Создаем схему
                using (var cmd = new NpgsqlCommand("CREATE SCHEMA IF NOT EXISTS video_games;", connection))
                {
                    await cmd.ExecuteNonQueryAsync();
                }
                
                var sqlFiles = new[]
                {
                    "01_reference_data.sql",
                    "02_game.sql",
                    "03_game_publisher.sql",
                    "04_game_platform.sql",
                    "05_region_sales.sql",
                    "06_users.sql"
                };
                
                foreach (var file in sqlFiles)
                {
                    var filePath = Path.Combine(seedPath, file);
                    if (File.Exists(filePath))
                    {
                        Console.WriteLine($"Executing {file}...");
                        var sql = await File.ReadAllTextAsync(filePath);
                        
                        // Исправляем синтаксис для PostgreSQL - убираем генерацию IDENTITY
                        sql = FixPostgreSqlSyntax(sql);
                        
                        using (var cmd = new NpgsqlCommand(sql, connection))
                        {
                            await cmd.ExecuteNonQueryAsync();
                        }
                        
                        Console.WriteLine($"Completed {file}");
                    }
                    else
                    {
                        Console.WriteLine($"File not found: {filePath}");
                    }
                }
            }
            
            // Перезагружаем контекст
            ChangeTracker.Clear();
            
            var gameCount = await Games.CountAsync();
            var publisherCount = await Publishers.CountAsync();
            var platformCount = await Platforms.CountAsync();
            var userCount = await Users.CountAsync();
            
            Console.WriteLine($"Seeding completed!");
            Console.WriteLine($"  Games: {gameCount}");
            Console.WriteLine($"  Publishers: {publisherCount}");
            Console.WriteLine($"  Platforms: {platformCount}");
            Console.WriteLine($"  Users: {userCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error seeding database: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }
    
    private string FixPostgreSqlSyntax(string sql)
    {
        // PostgreSQL справляется с GENERATED BY DEFAULT AS IDENTITY, но удаляем кавычки
        // Убираем лишние кавычки вокруг имен таблиц и колонок
        sql = sql.Replace("\"id\"", "id");
        sql = sql.Replace("\"game_name\"", "game_name");
        sql = sql.Replace("\"genre_id\"", "genre_id");
        sql = sql.Replace("\"genre_name\"", "genre_name");
        sql = sql.Replace("\"publisher_name\"", "publisher_name");
        sql = sql.Replace("\"platform_name\"", "platform_name");
        sql = sql.Replace("\"region_name\"", "region_name");
        sql = sql.Replace("\"username\"", "username");
        sql = sql.Replace("\"password\"", "password");
        sql = sql.Replace("\"role\"", "role");
        sql = sql.Replace("\"Id\"", "id");
        
        // Убираем CONSTRAINT fk_* из CREATE TABLE (они могут вызывать проблемы)
        // Но оставляем PRIMARY KEY
        
        return sql;
    }
}