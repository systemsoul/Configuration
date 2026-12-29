using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Intek_BackofficeConfig.Domain.Entities;
using ContextMenuAction = Intek_BackofficeConfig.Domain.Entities.ContextMenuAction;
using Feature = Intek_BackofficeConfig.Domain.Entities.Feature;
using FormConfig = Intek_BackofficeConfig.Domain.Entities.FormConfig;
using FormField = Intek_BackofficeConfig.Domain.Entities.FormField;
using Module = Intek_BackofficeConfig.Domain.Entities.Module;
using SearchBoxConfig = Intek_BackofficeConfig.Domain.Entities.SearchBoxConfig;

namespace Intek_BackofficeConfig.Infrastructure.Persistence.Configurations;

internal static class ConfigurationConstraints
{
    // The constraint deliberately checks the storage columns, not JSON. This
    // makes a mismatch between DefaultValueKind and its value fail at the DB.
    public const string DefaultValue =
        """
        (
            [DefaultValueKind] = 0
            AND [DefaultStringValue] IS NULL
            AND [DefaultIntegerValue] IS NULL
            AND [DefaultDecimalValue] IS NULL
            AND [DefaultBooleanValue] IS NULL
            AND [DefaultDateTimeValue] IS NULL
        ) OR
        (
            [DefaultValueKind] = 1
            AND [DefaultStringValue] IS NOT NULL
            AND [DefaultIntegerValue] IS NULL
            AND [DefaultDecimalValue] IS NULL
            AND [DefaultBooleanValue] IS NULL
            AND [DefaultDateTimeValue] IS NULL
        ) OR
        (
            [DefaultValueKind] = 2
            AND [DefaultStringValue] IS NULL
            AND [DefaultIntegerValue] IS NOT NULL
            AND [DefaultDecimalValue] IS NULL
            AND [DefaultBooleanValue] IS NULL
            AND [DefaultDateTimeValue] IS NULL
        ) OR
        (
            [DefaultValueKind] = 3
            AND [DefaultStringValue] IS NULL
            AND [DefaultIntegerValue] IS NULL
            AND [DefaultDecimalValue] IS NOT NULL
            AND [DefaultBooleanValue] IS NULL
            AND [DefaultDateTimeValue] IS NULL
        ) OR
        (
            [DefaultValueKind] = 4
            AND [DefaultStringValue] IS NULL
            AND [DefaultIntegerValue] IS NULL
            AND [DefaultDecimalValue] IS NULL
            AND [DefaultBooleanValue] IS NOT NULL
            AND [DefaultDateTimeValue] IS NULL
        ) OR
        (
            [DefaultValueKind] = 5
            AND [DefaultStringValue] IS NULL
            AND [DefaultIntegerValue] IS NULL
            AND [DefaultDecimalValue] IS NULL
            AND [DefaultBooleanValue] IS NULL
            AND [DefaultDateTimeValue] IS NOT NULL
        )
        """;

    public const string ValidatorParameterValue =
        """
        (
            [DataType] = 1
            AND [StringValue] IS NOT NULL
            AND [IntegerValue] IS NULL
            AND [DecimalValue] IS NULL
            AND [BooleanValue] IS NULL
            AND [DateTimeValue] IS NULL
        ) OR
        (
            [DataType] = 2
            AND [StringValue] IS NULL
            AND [IntegerValue] IS NOT NULL
            AND [DecimalValue] IS NULL
            AND [BooleanValue] IS NULL
            AND [DateTimeValue] IS NULL
        ) OR
        (
            [DataType] = 3
            AND [StringValue] IS NULL
            AND [IntegerValue] IS NULL
            AND [DecimalValue] IS NOT NULL
            AND [BooleanValue] IS NULL
            AND [DateTimeValue] IS NULL
        ) OR
        (
            [DataType] = 4
            AND [StringValue] IS NULL
            AND [IntegerValue] IS NULL
            AND [DecimalValue] IS NULL
            AND [BooleanValue] IS NOT NULL
            AND [DateTimeValue] IS NULL
        ) OR
        (
            [DataType] = 5
            AND [StringValue] IS NULL
            AND [IntegerValue] IS NULL
            AND [DecimalValue] IS NULL
            AND [BooleanValue] IS NULL
            AND [DateTimeValue] IS NOT NULL
        )
        """;
}

public sealed class PspConfiguration : IEntityTypeConfiguration<Psp>
{
    public void Configure(EntityTypeBuilder<Psp> builder)
    {
        builder.ToTable("Psps");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Abbreviation).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Logo).HasMaxLength(500);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class PspServiceConfiguration : IEntityTypeConfiguration<PspService>
{
    public void Configure(EntityTypeBuilder<PspService> builder)
    {
        builder.ToTable("PspServices");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.PspId, x.ServiceId }).IsUnique();
        builder.HasOne(x => x.Psp).WithMany(x => x.Services)
            .HasForeignKey(x => x.PspId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Service).WithMany(x => x.PspServices)
            .HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Modules).WithOne(x => x.PspService)
            .HasForeignKey(x => x.PspServiceId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("Modules");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => new { x.PspServiceId, x.Code }).IsUnique();
        builder.HasMany(x => x.Features).WithOne(x => x.Module)
            .HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.ToTable("Features");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => new { x.ModuleId, x.Code }).IsUnique();
        builder.HasOne(x => x.Module).WithMany(x => x.Features)
            .HasForeignKey(x => x.ModuleId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class FeatureExtensionConfiguration : IEntityTypeConfiguration<FeatureExtension>
{
    public void Configure(EntityTypeBuilder<FeatureExtension> builder)
    {
        builder.ToTable("FeatureExtensions", table =>
            table.HasCheckConstraint(
                "CK_FeatureExtensions_DifferentFeatures",
                "[SourceFeatureId] <> [TargetFeatureId]"));
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.SourceFeatureId, x.TargetFeatureId }).IsUnique();
        builder.HasOne(x => x.SourceFeature).WithMany(x => x.SourceExtensions)
            .HasForeignKey(x => x.SourceFeatureId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.TargetFeature).WithMany(x => x.TargetExtensions)
            .HasForeignKey(x => x.TargetFeatureId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FormConfigConfiguration : IEntityTypeConfiguration<FormConfig>
{
    public void Configure(EntityTypeBuilder<FormConfig> builder)
    {
        builder.ToTable("FormConfigs");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.FeatureId).IsUnique();
        builder.Property(x => x.LayoutType).HasConversion<int>();
        builder.HasOne(x => x.Feature).WithOne(x => x.FormConfig)
            .HasForeignKey<FormConfig>(x => x.FeatureId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class FormGroupConfiguration : IEntityTypeConfiguration<FormGroup>
{
    public void Configure(EntityTypeBuilder<FormGroup> builder)
    {
        builder.ToTable("FormGroups");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.HasIndex(x => new { x.FormConfigId, x.Code }).IsUnique();
        builder.HasOne(x => x.FormConfig).WithMany(x => x.Groups)
            .HasForeignKey(x => x.FormConfigId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.FeatureExtension).WithMany(x => x.FormGroups)
            .HasForeignKey(x => x.FeatureExtensionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FormFieldConfiguration : IEntityTypeConfiguration<FormField>
{
    public void Configure(EntityTypeBuilder<FormField> builder)
    {
        builder.ToTable("FormFields", table =>
            table.HasCheckConstraint("CK_FormFields_DefaultValue", ConfigurationConstraints.DefaultValue));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Label).HasMaxLength(200);
        builder.Property(x => x.Placeholder).HasMaxLength(300);
        builder.Property(x => x.ComponentType).HasConversion<int>();
        builder.Property(x => x.DefaultValueKind).HasConversion<int>();
        builder.Property(x => x.DefaultDecimalValue).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.FormConfigId, x.Key }).IsUnique();
        builder.HasOne(x => x.FormConfig).WithMany(x => x.Fields)
            .HasForeignKey(x => x.FormConfigId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.FormGroup).WithMany(x => x.Fields)
            .HasForeignKey(x => x.FormGroupId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FeatureExtension).WithMany(x => x.FormFields)
            .HasForeignKey(x => x.FeatureExtensionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ValidatorTypeConfiguration : IEntityTypeConfiguration<ValidatorType>
{
    public void Configure(EntityTypeBuilder<ValidatorType> builder)
    {
        builder.ToTable("ValidatorTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class ValidatorParameterDefinitionConfiguration : IEntityTypeConfiguration<ValidatorParameterDefinition>
{
    public void Configure(EntityTypeBuilder<ValidatorParameterDefinition> builder)
    {
        builder.ToTable("ValidatorParameterDefinitions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(100).IsRequired();
        builder.Property(x => x.DataType).HasConversion<int>();
        builder.HasIndex(x => new { x.ValidatorTypeId, x.Key }).IsUnique();
        builder.HasOne(x => x.ValidatorType).WithMany(x => x.Parameters)
            .HasForeignKey(x => x.ValidatorTypeId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class FormFieldValidatorConfiguration : IEntityTypeConfiguration<FormFieldValidator>
{
    public void Configure(EntityTypeBuilder<FormFieldValidator> builder)
    {
        builder.ToTable("FormFieldValidators");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ErrorMessage).HasMaxLength(500);
        builder.HasOne(x => x.FormField).WithMany(x => x.Validators)
            .HasForeignKey(x => x.FormFieldId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.ValidatorType).WithMany(x => x.FormFieldValidators)
            .HasForeignKey(x => x.ValidatorTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FormFieldValidatorParameterConfiguration : IEntityTypeConfiguration<FormFieldValidatorParameter>
{
    public void Configure(EntityTypeBuilder<FormFieldValidatorParameter> builder)
    {
        builder.ToTable("FormFieldValidatorParameters", table =>
            table.HasCheckConstraint("CK_ValidatorParameters_Value", ConfigurationConstraints.ValidatorParameterValue));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.DataType).HasConversion<int>();
        builder.Property(x => x.DecimalValue).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.FormFieldValidatorId, x.ValidatorParameterDefinitionId, x.Sequence }).IsUnique();
        builder.HasOne(x => x.FormFieldValidator).WithMany(x => x.Parameters)
            .HasForeignKey(x => x.FormFieldValidatorId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.ParameterDefinition).WithMany(x => x.Values)
            .HasForeignKey(x => x.ValidatorParameterDefinitionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class LookupSourceConfiguration : IEntityTypeConfiguration<LookupSource>
{
    public void Configure(EntityTypeBuilder<LookupSource> builder)
    {
        builder.ToTable("LookupSources");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class FormFieldLookupConfiguration : IEntityTypeConfiguration<FormFieldLookup>
{
    public void Configure(EntityTypeBuilder<FormFieldLookup> builder)
    {
        builder.ToTable("FormFieldLookups");
        builder.HasKey(x => x.FormFieldId);
        builder.HasOne(x => x.FormField).WithOne(x => x.Lookup)
            .HasForeignKey<FormFieldLookup>(x => x.FormFieldId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.LookupSource).WithMany(x => x.FormFields)
            .HasForeignKey(x => x.LookupSourceId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class FormFieldDataPickerConfiguration : IEntityTypeConfiguration<FormFieldDataPicker>
{
    public void Configure(EntityTypeBuilder<FormFieldDataPicker> builder)
    {
        builder.ToTable("FormFieldDataPickers");
        builder.HasKey(x => x.FormFieldId);
        builder.Property(x => x.PickerCode).HasMaxLength(100).IsRequired();
        builder.HasOne(x => x.FormField).WithOne(x => x.DataPicker)
            .HasForeignKey<FormFieldDataPicker>(x => x.FormFieldId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class GridConfigConfiguration : IEntityTypeConfiguration<GridConfig>
{
    public void Configure(EntityTypeBuilder<GridConfig> builder)
    {
        builder.ToTable("GridConfigs");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.FeatureId).IsUnique();
        builder.HasOne(x => x.Feature).WithOne(x => x.GridConfig)
            .HasForeignKey<GridConfig>(x => x.FeatureId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class GridColumnConfiguration : IEntityTypeConfiguration<GridColumn>
{
    public void Configure(EntityTypeBuilder<GridColumn> builder)
    {
        builder.ToTable("GridColumns");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DisplayName).HasMaxLength(200);
        builder.Property(x => x.Type).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Pipe).HasMaxLength(100);
        builder.Property(x => x.Direction).HasMaxLength(20);
        // Legacy grid contracts can contain repeated keys with different labels.
        // Rows remain distinct by Id/DisplayOrder; do not enforce Key uniqueness.
        builder.HasIndex(x => new { x.GridConfigId, x.Key });
        builder.HasOne(x => x.GridConfig).WithMany(x => x.Columns)
            .HasForeignKey(x => x.GridConfigId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.FeatureExtension).WithMany(x => x.GridColumns)
            .HasForeignKey(x => x.FeatureExtensionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class SearchBoxConfigConfiguration : IEntityTypeConfiguration<SearchBoxConfig>
{
    public void Configure(EntityTypeBuilder<SearchBoxConfig> builder)
    {
        builder.ToTable("SearchBoxConfigs");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.FeatureId).IsUnique();
        builder.HasOne(x => x.Feature).WithOne(x => x.SearchBoxConfig)
            .HasForeignKey<SearchBoxConfig>(x => x.FeatureId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SearchFieldConfiguration : IEntityTypeConfiguration<SearchField>
{
    public void Configure(EntityTypeBuilder<SearchField> builder)
    {
        builder.ToTable("SearchFields");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Key).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Label).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ComponentType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Operator).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Placeholder).HasMaxLength(300);
        builder.Property(x => x.FilterType).HasMaxLength(100);
        builder.Property(x => x.CollectionOperator).HasMaxLength(100);
        builder.Property(x => x.CollectionField).HasMaxLength(200);
        builder.Property(x => x.ControlName).HasMaxLength(200);
        builder.Property(x => x.RequireOneOfGroup).HasMaxLength(200);
        builder.Property(x => x.DependsOn).HasMaxLength(200);
        builder.Property(x => x.DateRangeStartControlName).HasMaxLength(200);
        builder.Property(x => x.PickerCode).HasMaxLength(100);
        builder.HasIndex(x => new { x.SearchBoxConfigId, x.Code }).IsUnique();
        builder.HasOne(x => x.SearchBoxConfig).WithMany(x => x.Fields)
            .HasForeignKey(x => x.SearchBoxConfigId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.LookupSource).WithMany(x => x.SearchFields)
            .HasForeignKey(x => x.LookupSourceId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FeatureExtension).WithMany(x => x.SearchFields)
            .HasForeignKey(x => x.FeatureExtensionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Options).WithOne(x => x.SearchField)
            .HasForeignKey(x => x.SearchFieldId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SearchFieldOptionConfiguration : IEntityTypeConfiguration<SearchFieldOption>
{
    public void Configure(EntityTypeBuilder<SearchFieldOption> builder)
    {
        builder.ToTable("SearchFieldOptions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Text).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ValueKind).HasConversion<int>();
        builder.Property(x => x.DecimalValue).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.SearchFieldId, x.DisplayOrder }).IsUnique();
    }
}

public sealed class ContextMenuConfigConfiguration : IEntityTypeConfiguration<ContextMenuConfig>
{
    public void Configure(EntityTypeBuilder<ContextMenuConfig> builder)
    {
        builder.ToTable("ContextMenuConfigs");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.FeatureId).IsUnique();
        builder.HasOne(x => x.Feature).WithOne(x => x.ContextMenuConfig)
            .HasForeignKey<ContextMenuConfig>(x => x.FeatureId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ContextMenuActionConfiguration : IEntityTypeConfiguration<ContextMenuAction>
{
    public void Configure(EntityTypeBuilder<ContextMenuAction> builder)
    {
        builder.ToTable("ContextMenuActions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ActionCode).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => new { x.ContextMenuConfigId, x.ActionCode }).IsUnique();
        builder.HasOne(x => x.ContextMenuConfig).WithMany(x => x.Actions)
            .HasForeignKey(x => x.ContextMenuConfigId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.FeatureExtension).WithMany(x => x.ContextMenuActions)
            .HasForeignKey(x => x.FeatureExtensionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PspSeedStateConfiguration : IEntityTypeConfiguration<PspSeedState>
{
    public void Configure(EntityTypeBuilder<PspSeedState> builder)
    {
        builder.ToTable("PspSeedStates");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Version).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => new { x.PspId, x.Version }).IsUnique();
        builder.HasOne(x => x.Psp).WithMany(x => x.SeedStates)
            .HasForeignKey(x => x.PspId).OnDelete(DeleteBehavior.Cascade);
    }
}
