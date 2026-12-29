using Intek_BackofficeConfig.Modules.Acquirer.PaymentGateWay;
using Intek_BackofficeConfig.Modules.Acquirer.Reports.Form9;
using Intek_BackofficeConfig.Modules.Acquirer.Reports.PaymentGateWay;
using MessageFeature = Intek_BackofficeConfig.Modules.Acquirer.BasicInfo.MessageFeature;

namespace Intek_BackofficeConfig.Strategies;

public sealed class RefahConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "Refah";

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
            
            
//درگاه پرداخت            

            VirtualMerchantFeature.Create(),
            AssignIPContextMenuFeature.Create(),
            AssignUserContextMenuFeature.Create(),
            InternetUserFeature.Create(),
            VirtualMerchantTxnReportFeature.Create(),
            PaymentGetWayMessageFeature.Create(),
            IPGroupRegistrationFeature.Create(),
            IPGroupRegistrationDetailFeature.Create(),
            PardakhtYarFeature.Create(),
            // گزارشات

            AllTransactionsFeature.Create(),
            RelatedTransactionContextMenuActionFeature.Create(),
            DetailTransactionContextMenuActionFeature.Create(),
            SwTxnDataFeature.Create(),
            RiskAlretFeature.Create(),
            IntTxnFeature.Create(),
            TransactionSummaryFeature.Create(),
            ChargeSellFeature.Create(),
            Form9Feature.Create(),
            // گزارشات درگاه پرداخت
            InvalidIPFeature.Create(),
            ReferrerFeature.Create(),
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
                }
            }
        };
    }
}