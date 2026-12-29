namespace Intek_BackofficeConfig.Strategies;

public class BNPLPnaConfigStrategy:IClientConfigStrategy
{
    public string ClientName => "BNPLPna";
         public Config Build()
         {



             var features = new List<Feature>()
             {
                 // اطلاعات پایه
              
                 CardGroupFeature.Create(),
                 AssignSegmentToCardGroupFeature.Create(),
                 SegmentFeature.Create(),
                 BackupSegmentFeature.Create(),
                 // عملیات کارت
                
                 //گزارشات
                 // تراکنش کارت
                 CardTransactionReportFeature.Create(),
                 CardTXNReportFeature.Create(),
                 TotalCardTransactionsReportFeature.Create(),
                 TotalCardTransactionsByCardGroupReportFeature.Create(),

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
                    Features =features,
                   
    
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
                    Enabled = true,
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
                        CreditCardBalanceReportFeature.Create(),
                        InstallmentPaymentPlanFeature.Create(),
                        CustomerCreditReportFeature.Create(),
                        CustomerPurchaseReportFeature.Create(),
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
                        DocumentTypeFeature.Create(),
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
                    ModuleName = "Security",
                    Enabled = true,
                    Features =
                    {
                        UserPnaFeature.Create(),
                        RoleFeature.Create()
                    }
                },
                new Module
                {
                    ModuleName = "Loyalty",
                    Enabled = true,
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
                
            }
        };
    }
}