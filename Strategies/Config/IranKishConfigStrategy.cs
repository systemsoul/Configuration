
using Intek_BackofficeConfig.Modules.Acquirer.Reports.Form9;

namespace Intek_BackofficeConfig.Strategies;

public sealed class IranKishConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "IRANKISH";

    public Config Build()
    {
        var features = new List<Feature>()
        {
            // اطلاعات پایه
            AcqCustomerFeature.CreateAcqCustomer(),
            EmployerFeature.Create(),
            EmployerBillContractFeature.Create(),
            MCCFeature.Create(),
            MessageFeature.Create(),
            BankFeature.Create(),
            MessageAssignToBankFeature.Create(),
            CompanyFeature.Create(),
            SubCompanyFeature.Create(),
            AcqBranchFeature.Create(),
            ChargeRepositoryThresholdFeature.Create(),
            AcqCardGroup.Create(),
            TerminalGroupFeature.Create(),
            AssignCardToCardGroupFeature.Create(),
            GroupAssignCardToCardGroupFeature.Create(),
            AcqFTPFeature.Create(),


            // پذیرنده
            MerchantFeature.Create(),
            BankAccountFeature.Create(),
            TerminalFeature.Create(),
            MultiAccountFeature.Create(),
            TerminalContextMenuDetailFeature.Create(),
            BlackListVersionFeature.Create(),
            FitFeature.Create(),
            FitDetailFeature.Create(),
            SettlementFeature.Create(),
            SettlementSettleDetailFeature.Create(),
            SettlementDiscountDetailFeature.Create(),
            TerminalMessageAssignmentContextMenuFeature.Create(),
            SettlementAssignmentContextMenuFeature.Create(),
            
        

            // گزارشات

            AllTransactionsFeature.Create(),
            RelatedTransactionContextMenuActionFeature.Create(),
            DetailTransactionContextMenuActionFeature.Create(),
            SwTxnDataFeature.Create(),
            RiskAlretFeature.Create(),
            IntTxnFeature.Create(),
            TransactionSummaryFeature.Create(),
            ChargeSellFeature.Create(),
            Form9Feature.Create()
        };

        // Extensions are seeded as FeatureExtension records; runtime composition moved to Application.
        return new Config
        {
            ClientName = ClientName,

            Modules =
            {
                new Module
                {
                    ModuleName = "Acquirer",
                    Enabled = true,
                    Features = features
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
                },
                new Module()
                {
                    ModuleName = "Monitoring",
                    Enabled = true,
                    Features =
                    {
                        //monitoring
            
                        MonitoringMessageFeature.Create(),
                        MonitoringUserAssignmentContextMenuFeature.Create(),
                        MonitoringUserFeature.Create(),
                        MonitoringMessageAssignmentContextMenuFeature.Create(),
                        MonitoringMessageLimitFeature.Create(),
                        UserTemplateMessageFeature.Create()

                    }
                }
            }
        };
    }
}