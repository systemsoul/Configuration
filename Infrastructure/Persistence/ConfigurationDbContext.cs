using Configuration.Domain.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// SQL Server persistence model for the configuration catalogs.
/// </summary>
public sealed class ConfigurationDbContext : DbContext
{
    public ConfigurationDbContext(DbContextOptions<ConfigurationDbContext> options)
        : base(options)
    {
    }

    public DbSet<PspEntity> Psps => Set<PspEntity>();
    public DbSet<ServiceEntity> Services => Set<ServiceEntity>();
    public DbSet<PspServiceEntity> PspServices => Set<PspServiceEntity>();
    public DbSet<ConfigurationModuleEntity> Modules => Set<ConfigurationModuleEntity>();
    public DbSet<FeatureDefinitionEntity> FeatureDefinitions => Set<FeatureDefinitionEntity>();
    public DbSet<PspFeatureEntity> PspFeatures => Set<PspFeatureEntity>();
    public DbSet<NavigationEntity> Navigations => Set<NavigationEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PspEntity>(entity =>
        {
            entity.ToTable("ConfigurationPsps");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(100);
            entity.Property(item => item.Name).HasMaxLength(200);
            entity.Property(item => item.Logo).HasMaxLength(1000);
            entity.HasIndex(item => item.Code).IsUnique();
            entity.HasMany(item => item.PspServices)
                .WithOne(item => item.Psp)
                .HasForeignKey(item => item.PspId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ServiceEntity>(entity =>
        {
            entity.ToTable("ConfigurationServices");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Code).HasMaxLength(100);
            entity.Property(item => item.Name).HasMaxLength(200);
            entity.HasIndex(item => item.Code).IsUnique();
            entity.HasMany(item => item.PspServices)
                .WithOne(item => item.Service)
                .HasForeignKey(item => item.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PspServiceEntity>(entity =>
        {
            entity.ToTable("ConfigurationPspServices");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => new { item.PspId, item.SortOrder });
            entity.HasIndex(item => new { item.ServiceId, item.PspId });
            entity.HasMany(item => item.Modules)
                .WithOne(item => item.PspService)
                .HasForeignKey(item => item.PspServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ConfigurationModuleEntity>(entity =>
        {
            entity.ToTable("ConfigurationModules");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200);
            entity.HasIndex(item => new { item.PspServiceId, item.SortOrder });
            entity.HasMany(item => item.Features)
                .WithOne(item => item.Module)
                .HasForeignKey(item => item.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FeatureDefinitionEntity>(entity =>
        {
            entity.ToTable("ConfigurationFeatureDefinitions");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id).HasMaxLength(200).ValueGeneratedNever();
            entity.Property(item => item.Key).HasMaxLength(500);
            entity.Property(item => item.Name).HasMaxLength(500);
            entity.Property(item => item.ServiceCode).HasMaxLength(200);
            entity.Property(item => item.ModuleName).HasMaxLength(200);
            entity.Property(item => item.ConfigurationJson).HasColumnType("nvarchar(max)");
            entity.HasMany(item => item.Assignments)
                .WithOne(item => item.Definition)
                .HasForeignKey(item => item.DefinitionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PspFeatureEntity>(entity =>
        {
            entity.ToTable("ConfigurationPspFeatures");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.DefinitionId).HasMaxLength(200);
            entity.Property(item => item.ConfigurationJson).HasColumnType("nvarchar(max)");
            entity.HasIndex(item => new { item.ModuleId, item.SortOrder });
            entity.HasIndex(item => item.DefinitionId);
        });

        modelBuilder.Entity<NavigationEntity>(entity =>
        {
            entity.ToTable("ConfigurationNavigations");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.ClientName).HasMaxLength(100);
            entity.Property(item => item.NavigationJson).HasColumnType("nvarchar(max)");
            entity.HasIndex(item => item.ClientName).IsUnique();
        });
    }
}
