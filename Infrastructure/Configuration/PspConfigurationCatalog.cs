// PSP compositions migrated from the existing configuration strategies.
using ApiFeature = Configuration.Contracts.Models.Feature;
using ApiModule = Configuration.Contracts.Models.Module;
using ApiConfig = Configuration.Contracts.Models.Config;
using Configuration.Application.Configuration;

namespace Configuration.Infrastructure.Configuration;

/// <summary>
/// تعریف ترکیب سرویس‌ها، ماژول‌ها و فیچرها برای هر PSP.
/// پیکربندی اختصاصی هر فیچر همچنان در FeatureCatalog است.
/// </summary>
public sealed class PspConfigurationCatalog : IPspConfigurationCatalog
{
    private readonly IFeatureCatalog _featureCatalog;
    private readonly IReadOnlyList<PspDefinition> Definitions = new[]
    {
        Psp("BNPLPna",
            Service("Issuer",
                Module("Issuer", "Issuer", true,
                    Feature("CardGroupFeature.Create"),
                    Feature("AssignSegmentToCardGroupFeature.Create"),
                    Feature("SegmentFeature.Create"),
                    Feature("BackupSegmentFeature.Create"),
                    Feature("CardTransactionReportFeature.Create"),
                    Feature("CardTXNReportFeature.Create"),
                    Feature("TotalCardTransactionsReportFeature.Create"),
                    Feature("TotalCardTransactionsByCardGroupReportFeature.Create")
                )
            ),
            Service("Customers",
                Module("Customers", "Customers", true,
                    Feature("CountryFeature.CreateCountry"),
                    Feature("ProvinceFeature.CreateProvince"),
                    Feature("CityFeature.CreateCity"),
                    Feature("IndividualCustomerFeature.CreateIndividualCustomer"),
                    Feature("LegalCustomerFeature.CreateLegalCustomer")
                )
            ),
            Service("BNPL",
                Module("BNPL", "BNPL", true,
                    Feature("BNPLLoyaltyRuleFeature.Create"),
                    Feature("CreditFileFeature.Create"),
                    Feature("AssignCreditFeature.Create"),
                    Feature("CreditAccountStatmentReportFeature.Create"),
                    Feature("CreditAccountStatmentByCardGroupReportFeature.Create"),
                    Feature("CreditStatementInstallmentsReportFeature.Create"),
                    Feature("CreditCardBalanceReportFeature.Create"),
                    Feature("InstallmentPaymentPlanFeature.Create"),
                    Feature("CustomerCreditReportFeature.Create"),
                    Feature("CustomerPurchaseReportFeature.Create")
                )
            ),
            Service("Accounting",
                Module("Accounting", "Accounting", true,
                    Feature("DocumentTypeFeature.Create"),
                    Feature("AccountHeadingFeature.Create"),
                    Feature("BranchFeature.Create"),
                    Feature("AccountTypeFeature.Create"),
                    Feature("FundFeature.Create"),
                    Feature("ChargeFundFeature.Create"),
                    Feature("AccountFeature.Create"),
                    Feature("DocumentFeature.Create"),
                    Feature("DocumentDetailActionFeature.Create"),
                    Feature("DocumentReturnActionFeature.Create"),
                    Feature("DocumentAmendmentFeature.Create"),
                    Feature("DocumentDetailReportFeature.Create"),
                    Feature("AccountTurnoverReportFeature.Create"),
                    Feature("FundDocumentReportFeature.Create"),
                    Feature("ChargeFundReportFeature.Create")
                )
            ),
            Service("Security",
                Module("Security", "Security", true,
                    Feature("UserPnaFeature.Create"),
                    Feature("RoleFeature.Create")
                )
            ),
            Service("Loyalty",
                Module("Loyalty", "Loyalty", true,
                    Feature("CustomerFeature.Create"),
                    Feature("CampaignFeature.Create"),
                    Feature("LoyaltyProgramFeature.Create"),
                    Feature("PartnerFeature.Create"),
                    Feature("AssignTerminalToPartnerFeature.Create"),
                    Feature("LoyaltyRewardFeature.Create"),
                    Feature("LoyaltyRuleFeature.Create")
                )
            )
        ),
        Psp("IRANKISH",
            Service("Acquirer",
                Module("Acquirer", "Acquirer", true,
                    Feature("AcqCustomerFeature.CreateAcqCustomer"),
                    Feature("EmployerFeature.Create"),
                    Feature("EmployerBillContractFeature.Create"),
                    Feature("MCCFeature.Create"),
                    Feature("MessageFeature.Create"),
                    Feature("BankFeature.Create"),
                    Feature("MessageAssignToBankFeature.Create"),
                    Feature("CompanyFeature.Create"),
                    Feature("SubCompanyFeature.Create"),
                    Feature("AcqBranchFeature.Create"),
                    Feature("ChargeRepositoryThresholdFeature.Create"),
                    Feature("AcqCardGroup.Create"),
                    Feature("TerminalGroupFeature.Create"),
                    Feature("AssignCardToCardGroupFeature.Create"),
                    Feature("GroupAssignCardToCardGroupFeature.Create"),
                    Feature("AcqFTPFeature.Create"),
                    Feature("MerchantFeature.Create"),
                    Feature("BankAccountFeature.Create"),
                    Feature("TerminalFeature.Create"),
                    Feature("MultiAccountFeature.Create"),
                    Feature("TerminalContextMenuDetailFeature.Create"),
                    Feature("BlackListVersionFeature.Create"),
                    Feature("FitFeature.Create"),
                    Feature("FitDetailFeature.Create"),
                    Feature("SettlementFeature.Create"),
                    Feature("SettlementSettleDetailFeature.Create"),
                    Feature("SettlementDiscountDetailFeature.Create"),
                    Feature("TerminalMessageAssignmentContextMenuFeature.Create"),
                    Feature("SettlementAssignmentContextMenuFeature.Create"),
                    Feature("AllTransactionsFeature.Create"),
                    Feature("RelatedTransactionContextMenuActionFeature.Create"),
                    Feature("DetailTransactionContextMenuActionFeature.Create"),
                    Feature("SwTxnDataFeature.Create"),
                    Feature("RiskAlretFeature.Create"),
                    Feature("IntTxnFeature.Create"),
                    Feature("TransactionSummaryFeature.Create"),
                    Feature("ChargeSellFeature.Create"),
                    Feature("Form9Feature.Create")
                )
            ),
            Service("Security",
                Module("Security", "Security", true,
                    Feature("UserFeature.Create"),
                    Feature("RoleFeature.Create")
                )
            ),
            Service("Monitoring",
                Module("Monitoring", "Monitoring", true,
                    Feature("MonitoringMessageFeature.Create"),
                    Feature("MonitoringUserAssignmentContextMenuFeature.Create"),
                    Feature("MonitoringUserFeature.Create"),
                    Feature("MonitoringMessageAssignmentContextMenuFeature.Create"),
                    Feature("MonitoringMessageLimitFeature.Create"),
                    Feature("UserTemplateMessageFeature.Create")
                )
            )
        ),
        Psp("PEC",
            Service("Issuer",
                Module("Issuer", "Issuer", true,
                    Feature("AdvancedSearchFeature.CreateAdvancedSearchBase", f => { f.SearchBoxConfigs?.Add(global::Configuration.Infrastructure.Modules.Issuer.CardOperation.AdvancedSearchFeature.CreateIsMana()); f.ColumnConfigs?.Add(global::Configuration.Infrastructure.Modules.Issuer.CardOperation.AdvancedSearchFeature.AddIsManaColumn()); f.ContextMenuActions?.Clear(); }),
                    Feature("ChangeCardChargeEnableFeature.Create"),
                    Feature("IssuancePrimaryPasswordActionFeature.Create"),
                    Feature("CardIssueRequestPecFeature.Create"),
                    Feature("ChargeRequestFeature.Create"),
                    Feature("ChargeRequestDetailActionFeature.Create"),
                    Feature("ShowErrorContextMenuFeature.Create"),
                    Feature("UnblockActionFeature.Create"),
                    Feature("ChargeRequestFinancialApproveActionFeature.Create"),
                    Feature("DailyDepositBalanceSummaryReportFeature.Create"),
                    Feature("ManaLogFeature.Create")
                )
            ),
            Service("Security",
                Module("Security", "Security", true,
                    Feature("UserFeature.Create"),
                    Feature("RoleFeature.Create")
                )
            )
        ),
        Psp("PNA",
            Service("Issuer",
                Module("Issuer", "Issuer", true,
                    Feature("SegmentFeature.Create"),
                    Feature("MarketFeature.Create"),
                    Feature("AgencyFeature.Create"),
                    Feature("CardPatternFeature.Create"),
                    Feature("CardGroupFeature.Create"),
                    Feature("AssignSegmentToCardGroupFeature.Create"),
                    Feature("CardCapabilityFeature.Create"),
                    Feature("CardCapabilityDetailFeature.Create"),
                    Feature("SwitchFeeFeature.Create"),
                    Feature("BackOfficeFeeFeature.Create"),
                    Feature("BackupSegmentFeature.Create"),
                    Feature("DefaultSegmentFeature.Create"),
                    Feature("DefaultSegmentRequestDetailFeature.Create"),
                    Feature("IssuancePrimaryPasswordActionFeature.Create"),
                    Feature("IssuanceSecondaryPasswordActionFeature.Create"),
                    Feature("AdvancedSearchPnaFeature.Create"),
                    Feature("SearchFeature.Create", f => { f.ColumnConfigs?.Add(global::Configuration.Infrastructure.Modules.Issuer.CardOperation.AdvancedSearchFeature.AddAgencyColumn()); }),
                    Feature("CardIssueRequestFeature.Create"),
                    Feature("CardIssueRequestDetailContextMenuActionFeature.Create"),
                    Feature("ChargeRequestFeature.Create"),
                    Feature("ChargeRequestDetailActionFeature.Create"),
                    Feature("ChargeRequestFinancialApproveActionFeature.Create"),
                    Feature("UnblockActionFeature.Create"),
                    Feature("BlockContextMenuActionFeature.Create"),
                    Feature("GiftCardRequestFeature.Create"),
                    Feature("GiftCardRequestContextMenuActionFeature.Create"),
                    Feature("GiftRequestFinancialApproveActionFeature.Create"),
                    Feature("FinancialApproveDetailFeature.Create"),
                    Feature("RenewalRequestFeature.Create"),
                    Feature("RenewalRequestDetailActionFeature.Create"),
                    Feature("ActivationFeature.Create"),
                    Feature("DeactivationFeature.Create"),
                    Feature("BlockingFeature.Create"),
                    Feature("UnblockingFeature.Create"),
                    Feature("ChangeAgencyFeature.Create"),
                    Feature("TerminalAssignToMarketFeature.Create"),
                    Feature("TerminalAssignToMarketRequestDetailFeature.Create"),
                    Feature("ChangePrimaryPINFeature.Create"),
                    Feature("ChangeSecondaryPINFeature.Create"),
                    Feature("ChangeCardGroupFeature.Create"),
                    Feature("ChangeContactFeature.Create"),
                    Feature("ChangeContactRequestDetailFeature.Create"),
                    Feature("ParentChildCardCapabilitiesFeature.Create"),
                    Feature("ParentChildCardCapabilityRequestDetailFeature.Create"),
                    Feature("RequestDetailContextMenuFeature.Create"),
                    Feature("ShowErrorContextMenuFeature.Create"),
                    Feature("CardTransactionReportFeature.Create"),
                    Feature("CardTXNReportFeature.Create"),
                    Feature("TotalCardTransactionsReportFeature.Create"),
                    Feature("TotalCardTransactionsByCardGroupReportFeature.Create"),
                    Feature("TransactionSummaryByDayReportFeature.Create"),
                    Feature("ChargeSummaryByCardGroupReportFeature.Create"),
                    Feature("CardRechargeReportFeature.Create"),
                    Feature("CardRechargeSummaryByRequestReportFeature.Create"),
                    Feature("CardRechargeSummaryReportFeature.Create"),
                    Feature("InitialRechargeTransactionCardBalanceReportFeature.Create"),
                    Feature("CardIssuanceSummaryReportFeature.Create"),
                    Feature("CardIssuanceSummaryByCategoryReportFeature.Create"),
                    Feature("CardBalanceReportFeature.Create"),
                    Feature("BalanceSummaryByCategoryReportFeature.Create"),
                    Feature("FloatBasedInterestReportFeature.Create"),
                    Feature("CardActivityReportFeature.Create"),
                    Feature("DepositTransactionBalanceByCardNoReportFeature.Create"),
                    Feature("DepositTransactionBalanceByCardGroupReportFeature.Create")
                )
            ),
            Service("Customers",
                Module("Customers", "Customers", true,
                    Feature("CountryFeature.CreateCountry"),
                    Feature("ProvinceFeature.CreateProvince"),
                    Feature("CityFeature.CreateCity"),
                    Feature("IndividualCustomerFeature.CreateIndividualCustomer"),
                    Feature("LegalCustomerFeature.CreateLegalCustomer")
                )
            ),
            Service("BNPL",
                Module("BNPL", "BNPL", false,
                    Feature("BNPLLoyaltyRuleFeature.Create"),
                    Feature("CreditFileFeature.Create"),
                    Feature("AssignCreditFeature.Create"),
                    Feature("CreditAccountStatmentReportFeature.Create"),
                    Feature("CreditAccountStatmentByCardGroupReportFeature.Create"),
                    Feature("CreditStatementInstallmentsReportFeature.Create"),
                    Feature("CreditCardBalanceReportFeature.Create")
                )
            ),
            Service("Accounting",
                Module("Accounting", "Accounting", true,
                    Feature("AccountHeadingFeature.Create"),
                    Feature("BranchFeature.Create"),
                    Feature("AccountTypeFeature.Create"),
                    Feature("FundFeature.Create"),
                    Feature("ChargeFundFeature.Create"),
                    Feature("AccountFeature.Create"),
                    Feature("DocumentFeature.Create"),
                    Feature("DocumentDetailActionFeature.Create"),
                    Feature("DocumentReturnActionFeature.Create"),
                    Feature("DocumentAmendmentFeature.Create"),
                    Feature("DocumentDetailReportFeature.Create"),
                    Feature("AccountTurnoverReportFeature.Create"),
                    Feature("FundDocumentReportFeature.Create"),
                    Feature("ChargeFundReportFeature.Create")
                )
            ),
            Service("Loyalty",
                Module("Loyalty", "Loyalty", false,
                    Feature("CustomerFeature.Create"),
                    Feature("CampaignFeature.Create"),
                    Feature("LoyaltyProgramFeature.Create"),
                    Feature("PartnerFeature.Create"),
                    Feature("AssignTerminalToPartnerFeature.Create"),
                    Feature("LoyaltyRewardFeature.Create"),
                    Feature("LoyaltyRuleFeature.Create")
                )
            ),
            Service("Acquirer",
                Module("Acquirer", "Acquirer", true,
                    Feature("AcqCustomerFeature.CreateAcqCustomer"),
                    Feature("AcqLegalCustomerFeature.CreateAcqCustomer"),
                    Feature("EmployerFeature.Create"),
                    Feature("EmployerBillContractFeature.Create"),
                    Feature("MCCFeature.Create"),
                    Feature("MessageFeature.Create"),
                    Feature("BankFeature.Create"),
                    Feature("MessageAssignToBankFeature.Create"),
                    Feature("CompanyFeature.Create"),
                    Feature("SubCompanyFeature.Create"),
                    Feature("AcqBranchFeature.Create"),
                    Feature("ChargeRepositoryThresholdFeature.Create"),
                    Feature("AcqCardGroup.Create"),
                    Feature("TerminalGroupFeature.Create"),
                    Feature("AssignCardToCardGroupFeature.Create"),
                    Feature("GroupAssignCardToCardGroupFeature.Create"),
                    Feature("AcqFTPFeature.Create"),
                    Feature("MerchantFeature.Create"),
                    Feature("BankAccountFeature.Create"),
                    Feature("TerminalFeature.Create"),
                    Feature("MultiAccountFeature.Create"),
                    Feature("TerminalContextMenuDetailFeature.Create"),
                    Feature("BlackListVersionFeature.Create"),
                    Feature("FitFeature.Create"),
                    Feature("FitDetailFeature.Create"),
                    Feature("SettlementFeature.Create"),
                    Feature("SettlementSettleDetailFeature.Create"),
                    Feature("SettlementDiscountDetailFeature.Create"),
                    Feature("TerminalMessageAssignmentContextMenuFeature.Create"),
                    Feature("SettlementAssignmentContextMenuFeature.Create"),
                    Feature("Form9Feature.Create"),
                    Feature("AllTransactionsFeature.Create"),
                    Feature("RelatedTransactionContextMenuActionFeature.Create"),
                    Feature("DetailTransactionContextMenuActionFeature.Create"),
                    Feature("SwTxnDataFeature.Create"),
                    Feature("RiskAlretFeature.Create"),
                    Feature("IntTxnFeature.Create"),
                    Feature("TransactionSummaryFeature.Create"),
                    Feature("ChargeSellFeature.Create"),
                    Feature("RefundTxnFeature.Create"),
                    Feature("RefundFeature.Create"),
                    Feature("AssignTerminalToGroupTerminalFeature.Create")
                )
            ),
            Service("Security",
                Module("Security", "Security", true,
                    Feature("UserPnaFeature.Create"),
                    Feature("RoleFeature.Create")
                )
            )
        ),
        Psp("Refah",
            Service("Acquirer",
                Module("Acquirer", "Acquirer", true,
                    Feature("AcqCustomerFeature.CreateAcqCustomer"),
                    Feature("EmployerFeature.Create"),
                    Feature("EmployerBillContractFeature.Create"),
                    Feature("MCCFeature.Create"),
                    Feature("MessageFeature.Create"),
                    Feature("BankFeature.Create"),
                    Feature("MessageAssignToBankFeature.Create"),
                    Feature("CompanyFeature.Create"),
                    Feature("SubCompanyFeature.Create"),
                    Feature("AcqBranchFeature.Create"),
                    Feature("ChargeRepositoryThresholdFeature.Create"),
                    Feature("AcqCardGroup.Create"),
                    Feature("TerminalGroupFeature.Create"),
                    Feature("AssignCardToCardGroupFeature.Create"),
                    Feature("GroupAssignCardToCardGroupFeature.Create"),
                    Feature("AcqFTPFeature.Create"),
                    Feature("MerchantFeature.Create"),
                    Feature("BankAccountFeature.Create"),
                    Feature("TerminalFeature.Create"),
                    Feature("MultiAccountFeature.Create"),
                    Feature("TerminalContextMenuDetailFeature.Create"),
                    Feature("BlackListVersionFeature.Create"),
                    Feature("FitFeature.Create"),
                    Feature("FitDetailFeature.Create"),
                    Feature("SettlementFeature.Create"),
                    Feature("SettlementSettleDetailFeature.Create"),
                    Feature("SettlementDiscountDetailFeature.Create"),
                    Feature("TerminalMessageAssignmentContextMenuFeature.Create"),
                    Feature("SettlementAssignmentContextMenuFeature.Create"),
                    Feature("VirtualMerchantFeature.Create"),
                    Feature("AssignIPContextMenuFeature.Create"),
                    Feature("AssignUserContextMenuFeature.Create"),
                    Feature("InternetUserFeature.Create"),
                    Feature("VirtualMerchantTxnReportFeature.Create"),
                    Feature("PaymentGetWayMessageFeature.Create"),
                    Feature("IPGroupRegistrationFeature.Create"),
                    Feature("IPGroupRegistrationDetailFeature.Create"),
                    Feature("PardakhtYarFeature.Create"),
                    Feature("AllTransactionsFeature.Create"),
                    Feature("RelatedTransactionContextMenuActionFeature.Create"),
                    Feature("DetailTransactionContextMenuActionFeature.Create"),
                    Feature("SwTxnDataFeature.Create"),
                    Feature("RiskAlretFeature.Create"),
                    Feature("IntTxnFeature.Create"),
                    Feature("TransactionSummaryFeature.Create"),
                    Feature("ChargeSellFeature.Create"),
                    Feature("Form9Feature.Create"),
                    Feature("InvalidIPFeature.Create"),
                    Feature("ReferrerFeature.Create")
                )
            ),
            Service("Security",
                Module("Security", "Security", true,
                    Feature("UserFeature.Create"),
                    Feature("RoleFeature.Create")
                )
            )
        ),
    };

    public PspConfigurationCatalog(IFeatureCatalog featureCatalog)
    {
        _featureCatalog = featureCatalog ?? throw new ArgumentNullException(nameof(featureCatalog));
    }

    public IReadOnlyList<PspDefinition> All => Definitions;

    public ApiConfig Build(string clientCode)
    {
        var definition = Get(clientCode);
        var config = new ApiConfig { ClientName = definition.Code };

        foreach (var service in definition.Services)
        {
            foreach (var module in service.Modules)
            {
                var features = module.Features.Select(reference =>
                {
                    var feature = _featureCatalog.Get(reference.FeatureId).Factory();
                    reference.Customize?.Invoke(feature);
                    return feature;
                }).ToList();

                config.Modules.Add(new ApiModule
                {
                    ModuleName = module.Name,
                    Enabled = module.IsEnabled,
                    Features = features,
                });
            }
        }

        return config;
    }

    public PspDefinition Get(string clientCode)
    {
        var definition = Definitions.FirstOrDefault(item =>
            string.Equals(item.Code, clientCode, StringComparison.OrdinalIgnoreCase));

        return definition ?? throw new InvalidOperationException(
            $"PSP '{clientCode}' is not registered.");
    }

    private static PspDefinition Psp(string code, params ServiceDefinition[] services) =>
        new(code, services);

    private static ServiceDefinition Service(string code, params ModuleDefinition[] modules) =>
        new(code, modules);

    private static ModuleDefinition Module(string serviceCode, string name, bool isEnabled, params FeatureReference[] features) =>
        new(serviceCode, name, isEnabled, features);

    private static FeatureReference Feature(string id, Action<ApiFeature>? customize = null) =>
        new(id, customize);
}
