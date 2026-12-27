namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class SettlementFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:Settlement",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                // CreateId(),
                CreateTitle(),
                CreateIsActive(),
                CreateIsPcToPos()
            },
            ColumnConfigs = Columns(),
            FormConfig = new FormConfig
            {
                Type = "simple",
                Elements =
                {
                    new FormField { Key = "title", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "switchId", Validators = new() { new RequiredValidator() }  },
                    new FormField { Key = "isActive", DefaultValue = true, Validators = null  },
                    new FormField { Key = "pcToPos", DefaultValue = false, Validators = null  },
                }
            }
        };
    }

    // ----- Searchbox Field Builders -----
    // private static SearchBoxConfig CreateId() => new()
    // {
    //     Key = "id",
    //     Label = "شناسه",
    //     ComponentType = "number",
    //     UseDirectiveValue = false,
    //     Operator = "eq",
    //     Placeholder = "شناسه"
    // };
    private static SearchBoxConfig CreateTitle() => new()
    {
        Key = "title",
        Label = "عنوان",
        ComponentType = "text",
        UseDirectiveValue = false,
        Operator = "contains",
        Placeholder = "جستجو براساس عنوان"
    };
    

    private static SearchBoxConfig CreateIsPcToPos() => CreateToggle("pcToPos", "اتصال به رایانه", "بله", "خیر");

    private static SearchBoxConfig CreateIsActive() => CreateToggle("isActive", "وضعیت", "فعال", "غیرفعال");

    private static SearchBoxConfig CreateToggle(string key, string label, string? firstText = null, string? secondText = null)
    {
        return new SearchBoxConfig
        {
            Key = key,
            Label = label,
            ComponentType = "button-toggle",
            UseDirectiveValue = false,
            Operator = "eq",
            ButtonToggleItems = new ButtonToggleItem
            {
                Items = new List<ButtonToggle>
                {
                    new ButtonToggle { Text = firstText ?? "فعال", Value = true, Checked = false },
                    new ButtonToggle { Text = secondText ?? "غیر فعال", Value = false, Checked = false },
                    new ButtonToggle { Text = "همه", Value = null, Checked = true }
                }
            }
        };
    }

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "title",
            DisplayName = "عنوان",
        },
        new ColumnConfig
        {
            Key = "isActive",
            DisplayName = "وضعیت",
            Pipe = "active-inactive"
        },
        new ColumnConfig
        {
            Key = "pcToPos",
            DisplayName = "اتصال به رایانه",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "switchId",
            ExcludeFromTable = true,
        }
    };
}
