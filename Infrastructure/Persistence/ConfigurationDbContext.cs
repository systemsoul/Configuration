using Microsoft.EntityFrameworkCore;
using Intek_BackofficeConfig.Domain.Entities;
using ContextMenuAction = Intek_BackofficeConfig.Domain.Entities.ContextMenuAction;
using Feature = Intek_BackofficeConfig.Domain.Entities.Feature;
using FormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using FormField = Intek_BackofficeConfig.Domain.Entities.FormField;
using Module = Intek_BackofficeConfig.Domain.Entities.Module;
using SearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;
using Service = Intek_BackofficeConfig.Domain.Entities.Service;

namespace Intek_BackofficeConfig.Infrastructure.Persistence;

public sealed class ConfigurationDbContext : DbContext
{
    public ConfigurationDbContext(DbContextOptions<ConfigurationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Psp> Psps => Set<Psp>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<PspService> PspServices => Set<PspService>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<Feature> Features => Set<Feature>();
    public DbSet<FeatureExtension> FeatureExtensions => Set<FeatureExtension>();
    public DbSet<FormConfig> FormConfigs => Set<FormConfig>();
    public DbSet<FormGroup> FormGroups => Set<FormGroup>();
    public DbSet<FormField> FormFields => Set<FormField>();
    public DbSet<ValidatorType> ValidatorTypes => Set<ValidatorType>();
    public DbSet<ValidatorParameterDefinition> ValidatorParameterDefinitions => Set<ValidatorParameterDefinition>();
    public DbSet<FormFieldValidator> FormFieldValidators => Set<FormFieldValidator>();
    public DbSet<FormFieldValidatorParameter> FormFieldValidatorParameters => Set<FormFieldValidatorParameter>();
    public DbSet<LookupSource> LookupSources => Set<LookupSource>();
    public DbSet<FormFieldLookup> FormFieldLookups => Set<FormFieldLookup>();
    public DbSet<FormFieldDataPicker> FormFieldDataPickers => Set<FormFieldDataPicker>();
    public DbSet<GridConfig> GridConfigs => Set<GridConfig>();
    public DbSet<GridColumn> GridColumns => Set<GridColumn>();
    public DbSet<SearchBoxConfig> SearchBoxConfigs => Set<SearchBoxConfig>();
    public DbSet<SearchField> SearchFields => Set<SearchField>();
    public DbSet<SearchFieldOption> SearchFieldOptions => Set<SearchFieldOption>();
    public DbSet<ContextMenuConfig> ContextMenuConfigs => Set<ContextMenuConfig>();
    public DbSet<ContextMenuAction> ContextMenuActions => Set<ContextMenuAction>();
    public DbSet<PspSeedState> PspSeedStates => Set<PspSeedState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConfigurationDbContext).Assembly);
    }
}
