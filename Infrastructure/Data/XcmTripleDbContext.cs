using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.Entities;
using System;
using System.IO;

namespace XcmTriple.Infrastructure.Data;

public class XcmTripleDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<ProductConfig> ProductConfigs => Set<ProductConfig>();
    public DbSet<DetectionTask> DetectionTasks => Set<DetectionTask>();
    public DbSet<DetectionLog> DetectionLogs => Set<DetectionLog>();
    public DbSet<SystemLog> SystemLogs => Set<SystemLog>();
    public DbSet<User> Users => Set<User>();
    public DbSet<XcmTriple.Core.Entities.Configuration> Configurations => Set<XcmTriple.Core.Entities.Configuration>();
    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // AppContext.BaseDirectory 指向 XcmTriple/App/bin/Debug/net10.0/
        // 向上5层到项目根 (/Users/insight/Triple-xcm/)，再加上 XcmTriple/Infrastructure/xcmtriple.db
        var projectRoot = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var dbPath = Path.Combine(projectRoot, "XcmTriple", "Infrastructure", "xcmtriple.db");

        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(XcmTripleDbContext).Assembly);
    }
}