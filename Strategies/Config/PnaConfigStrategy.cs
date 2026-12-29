using Intek_BackofficeConfig.Modules.Acquirer.Reports.Form9;
using Intek_BackofficeConfig.Modules.Acquirer.Reports.RefundTxn;

namespace Intek_BackofficeConfig.Strategies;

public sealed class PnaConfigStrategy : IClientConfigStrategy
{
    public string ClientName => "PNA";

    public Config Build()
    {
        

        var search = SearchFeature.Create();
        search?.ColumnConfigs?.Add(AdvancedSearchFeature.AddAgencyColumn());
        
        var features = new List<Feature>()
        {
            // اطلاعات پایه
            SegmentFeature.Create(),
            MarketFeature.Create(),
            AgencyFeature.Create(),
            CardPatternFeature.Create(),
            CardGroupFeature.Create(),
            AssignSegmentToCardGroupFeature.Create(),
            CardCapabilityFeature.Create(),
            CardCapabilityDetailFeature.Create(),
            SwitchFeeFeature.Create(),
            BackOfficeFeeFeature.Create(),
            BackupSegmentFeature.Create(),
            DefaultSegmentFeature.Create(),
            DefaultSegmentRequestDetailFeature.Create(),
            IssuancePrimaryPasswordActionFeature.Create(),
            IssuanceSecondaryPasswordActionFeature.Create(),

            // عملیات کارت
            AdvancedSearchPnaFeature.Create(),
            search,

            CardIssueRequestFeature.Create(),
            CardIssueRequestDetailContextMenuActionFeature.Create(),
            ChargeRequestFeature.Create(),
            ChargeRequestDetailActionFeature.Create(),
            ChargeRequestFinancialApproveActionFeature.Create(),
            UnblockActionFeature.Create(),
            BlockContextMenuActionFeature.Create(),
            GiftCardRequestFeature.Create(),
            GiftCardRequestContextMenuActionFeature.Create(),
            GiftRequestFinancialApproveActionFeature.Create(),
            // برای بخش جزئیات عملیات دارندگان
            FinancialApproveDetailFeature.Create(),

            RenewalRequestFeature.Create(),
            RenewalRequestDetailActionFeature.Create(),

            // test
            //TestFeature.Create(),


            // عملیات گروهی کارت
            ActivationFeature.Create(),
            DeactivationFeature.Create(),
            BlockingFeature.Create(),
            UnblockingFeature.Create(),
            ChangeAgencyFeature.Create(),
            TerminalAssignToMarketFeature.Create(),
            TerminalAssignToMarketRequestDetailFeature.Create(),
            ChangePrimaryPINFeature.Create(),
            ChangeSecondaryPINFeature.Create(),
            ChangeCardGroupFeature.Create(),
            ChangeContactFeature.Create(),
            ChangeContactRequestDetailFeature.Create(),
            ParentChildCardCapabilitiesFeature.Create(),
            ParentChildCardCapabilityRequestDetailFeature.Create(),
            RequestDetailContextMenuFeature.Create(),
            ShowErrorContextMenuFeature.Create(),

            // گزارشات
            // تراکنش کارت
            CardTransactionReportFeature.Create(),
            CardTXNReportFeature.Create(),
            TotalCardTransactionsReportFeature.Create(),
            TotalCardTransactionsByCardGroupReportFeature.Create(),

            // شارژ کارت
            TransactionSummaryByDayReportFeature.Create(),
            ChargeSummaryByCardGroupReportFeature.Create(),
            CardRechargeReportFeature.Create(),
            CardRechargeSummaryByRequestReportFeature.Create(),
            CardRechargeSummaryReportFeature.Create(),
            InitialRechargeTransactionCardBalanceReportFeature.Create(),

            // صدور کارت 
            CardIssuanceSummaryReportFeature.Create(),
            CardIssuanceSummaryByCategoryReportFeature.Create(),
            CardBalanceReportFeature.Create(),
            BalanceSummaryByCategoryReportFeature.Create(),

            // سایر گزارشات
            FloatBasedInterestReportFeature.Create(),
            CardActivityReportFeature.Create(),
            //AdvancedSearchFeature.CreateExportExcelFeature()

            // گزارشات تجمیعی
            DepositTransactionBalanceByCardNoReportFeature.Create(),
            DepositTransactionBalanceByCardGroupReportFeature.Create(),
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
                    Features = features,
    
                },
                new Module
                {
                    ModuleName = "Customers",
                    Enabled = true,
                    Features =
                    {
                        CountryFeature.CreateCountry(),
                        ProvinceFeature.CreateProvince(),
                        CityFeature.CreateCity(),
                        IndividualCustomerFeature.CreateIndividualCustomer(),
                        LegalCustomerFeature.CreateLegalCustomer(),
                    }
                },
                new Module
                {
                    ModuleName = "BNPL",
                    Enabled = false,
                    Features =
                    {
                        // اطلاعات پایه
                        BNPLLoyaltyRuleFeature.Create(),
                        CreditFileFeature.Create(),
                        AssignCreditFeature.Create(),


                        // گزارشات
                        CreditAccountStatmentReportFeature.Create(),
                        CreditAccountStatmentByCardGroupReportFeature.Create(),
                        CreditStatementInstallmentsReportFeature.Create(),
                        CreditCardBalanceReportFeature.Create()
                    },
                },
                new Module
                {
                    ModuleName = "Accounting",
                    Enabled = true,
                    Features =
                    {
                        // اطلاعات پایه

                        // نوع سند
                        // DocumentTypeFeature.Create(),
                        AccountHeadingFeature.Create(),
                        BranchFeature.Create(),

                        // نوع حساب
                        AccountTypeFeature.Create(),

                        // صندوق
                        FundFeature.Create(),
                        ChargeFundFeature.Create(), // شارژ صندوق

                        // حساب
                        AccountFeature.Create(),

                        // اسناد
                        DocumentFeature.Create(),
                        DocumentDetailActionFeature.Create(),
                        DocumentReturnActionFeature.Create(),
                        DocumentAmendmentFeature.Create(),

                        // گزارشات
                        DocumentDetailReportFeature.Create(),
                        AccountTurnoverReportFeature.Create(),
                        FundDocumentReportFeature.Create(),
                        ChargeFundReportFeature.Create()
                    }
                },
                new Module
                {
                    ModuleName = "Loyalty",
                    Enabled = false,
                    Features =
                    {
                        CustomerFeature.Create(),
                        CampaignFeature.Create(),
                        LoyaltyProgramFeature.Create(),
                        PartnerFeature.Create(),
                        AssignTerminalToPartnerFeature.Create(),
                        LoyaltyRewardFeature.Create(),
                        LoyaltyRuleFeature.Create(),
                    }
                },
                new Module
                {
                    ModuleName = "Acquirer",
                    Enabled = true,
                    Features =
                    {
                        // اطلاعات پایه
                        AcqCustomerFeature.CreateAcqCustomer(),
                        AcqLegalCustomerFeature.CreateAcqCustomer(),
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
                        Form9Feature.Create(),
                
                        // گزارشات
                
                        AllTransactionsFeature.Create(),
                        RelatedTransactionContextMenuActionFeature.Create(),
                        DetailTransactionContextMenuActionFeature.Create(),
                        SwTxnDataFeature.Create(),
                        RiskAlretFeature.Create(),
                        IntTxnFeature.Create(),
                        TransactionSummaryFeature.Create(),
                        ChargeSellFeature.Create(),
                        RefundTxnFeature.Create(),
                        
                        // باز پرداخت وجه
                        RefundFeature.Create(),
                        // عملیات گروهی
                        AssignTerminalToGroupTerminalFeature.Create(),
                    }
                },
                new Module
                {
                    ModuleName = "Security",
                    Enabled = true,
                    Features =
                    {
                        UserPnaFeature.Create(),
                        RoleFeature.Create()
                    }
                },
                
            }
        };
    }
}
