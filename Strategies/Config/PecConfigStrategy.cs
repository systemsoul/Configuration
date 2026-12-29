namespace Intek_BackofficeConfig.Strategies;

public sealed class PecConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "PEC";

    public Config Build()
    {
        var advancedSearch = AdvancedSearchFeature.CreateAdvancedSearchBase();
        advancedSearch?.SearchBoxConfigs?.Add(AdvancedSearchFeature.CreateIsMana());
        advancedSearch?.ColumnConfigs?.Add(AdvancedSearchFeature.AddIsManaColumn());
        advancedSearch?.ContextMenuActions?.Clear();
        var features = new List<Feature>
        {
            // CardIssuanceFeature is not implemented in the legacy source; these entries are omitted.

            advancedSearch,

            ChangeCardChargeEnableFeature.Create(),
            IssuancePrimaryPasswordActionFeature.Create(),

            CardIssueRequestPecFeature.Create(), // صدور کارت
            ChargeRequestFeature.Create(), // شارژ کارت

            ChargeRequestDetailActionFeature.Create(),
            ShowErrorContextMenuFeature.Create(),

            UnblockActionFeature.Create(),
            ChargeRequestFinancialApproveActionFeature.Create(),
            
            //گزارشات
            DailyDepositBalanceSummaryReportFeature.Create(),
            // لاگ
            ManaLogFeature.Create(),
        };

        // Extensions are seeded as FeatureExtension records; runtime composition moved to Application.

        return new Config
        {
            ClientName = ClientName,
            Modules =
            {
                new Module
                {
                    ModuleName = "Issuer",
                    Enabled = true,
                    Features = features
                    //{
                    //    advancedSearch,
                    //    //FeatureCatalog.CreateExportExcelFeature()
                    //}
                },
                new Module
                {
                    ModuleName = "Security",
                    Enabled = true,
                    Features =
                    {
                        UserFeature.Create(),
                        RoleFeature.Create()
                    }
                }
            }
        };
    }
}
