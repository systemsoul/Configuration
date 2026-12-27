using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Infrastructure.Strategies.Navigation;

public class PnaNavigationStrategy : IClientNavigationStrategy
{
    public string ClientName => "PNA";

    public Contracts.Models.Navigations.Navigation Build()
    {
        return new Contracts.Models.Navigations.Navigation()
        {
            ClientName = ClientName,

            Modules = new List<NavigationModule>()
            {
                new NavigationModule()
                {
                    Key = "Issuer",
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.DASHBOARD",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/issuer",
                                Permission = "Issuer"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO",
                                Icon = "mat_solid:tune",
                                Permissions = new List<string>
                                {
                                    "Issuer.CardGroups.View",
                                    "Issuer.CardPattern.View",
                                    "Issuer.Segments.View",
                                    "Issuer.Agencies.View",
                                    "Issuer.Markets.View",
                                    "Issuer.CardCapabilities.View",
                                    "Issuer.BackOfficeFee.View",
                                    "Issuer.DefaultSegments.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CARD_GROUP",
                                        Icon = "heroicons_outline:credit-card",
                                        Route = "/issuer/basic-info/card-group",
                                        Permission = "Issuer.CardGroups.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CARD_PATTERNS",
                                        Icon = "mat_outline:pattern",
                                        Route = "/issuer/basic-info/card-patterns",
                                        Permission = "Issuer.CardPattern.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.SEGMENT",
                                        Icon = "feather:trello",
                                        Route = "/issuer/basic-info/segment",
                                        Permission = "Issuer.Segments.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.AGENCIES",
                                        Icon = "feather:airplay",
                                        Route = "/issuer/basic-info/agencies",
                                        Permission = "Issuer.Agencies.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.MARKETS",
                                        Icon = "heroicons_outline:map-pin",
                                        Route = "/issuer/basic-info/markets",
                                        Permission = "Issuer.Markets.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CARD_CAPABALITIES",
                                        Icon = "feather:credit-card",
                                        Route = "/issuer/basic-info/card-capabilities",
                                        Permission = "Issuer.CardCapabilities.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.BACKOFFICE_FEE",
                                        Icon = "heroicons_outline:currency-dollar",
                                        Route = "/issuer/basic-info/backoffice-fee",
                                        Permission = "Issuer.BackOfficeFee.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.SWITCH_FEE",
                                        Icon = "heroicons_outline:currency-dollar",
                                        Route = "/issuer/basic-info/switch-fee",
                                        Permission = "Issuer.SwitchFee.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.DEFAULT_SEGMENT",
                                        Icon = "feather:trello",
                                        Route = "/issuer/basic-info/default-segment",
                                        Permission = "Issuer.DefaultSegments.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION",
                                Icon = "heroicons_outline:credit-card",
                                Permissions = new List<string>
                                {
                                    "Issuer.AdvancedSearch.View",
                                    "Issuer.SearchCard.View",
                                    "Issuer.IssueCards.View",
                                    "Issuer.RenewalCards.View",
                                    "Issuer.ChargeCards.View",
                                    "Issuer.GiftCards.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.SEARCH",
                                        Icon = "mat_outline:search",
                                        Route = "/issuer/card-operation/search",
                                        Permission = "Issuer.SearchCard.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.ADVANCED_SEARCH",
                                        Icon = "material_twotone:manage_search",
                                        Route = "/issuer/card-operation/advanced-search",
                                        Permission = "Issuer.AdvancedSearch.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.CHARGE_REQUEST",
                                        Icon = "heroicons_outline:document-arrow-down",
                                        Route = "/issuer/card-operation/charge-request",
                                        Permission = "Issuer.ChargeCards.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.CARD-ISSUE_REQUEST",
                                        Icon = "heroicons_outline:credit-card",
                                        Route = "/issuer/card-operation/card-issue-requests",
                                        Permission = "Issuer.IssueCards.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.GIFT_CARD_REQUEST",
                                        Icon = "heroicons_outline:gift",
                                        Route = "/issuer/card-operation/gift-card-requests",
                                        Permission = "Issuer.GiftCards.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.RENEWAL_REQUEST",
                                        Icon = "heroicons_outline:credit-card",
                                        Route = "/issuer/card-operation/renewal-requests",
                                        Permission = "Issuer.RenewalCards.View"

                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION",
                                Icon = "heroicons_outline:wallet",
                                Permissions = new List<string>
                                {
                                  "Issuer.GroupCardParentChildAbility.View",
                                  "Issuer.GroupCardActivation.View",
                                  "Issuer.GroupCardDeactivation.View",
                                  "Issuer.GroupCardBlock.View",
                                  "Issuer.GroupCardUnBlock.View",
                                  "Issuer.GroupCardChangeAgencies.View",
                                  "Issuer.GroupCardAllocateTerminalMarket.View",
                                  "Issuer.GroupCardPrimaryPassword.View",
                                  "Issuer.GroupCardSecondryPassword.View",
                                  "Issuer.GroupCardContactInfo.View",
                                  "Issuer.GroupCardChangeCardGroup.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title =
                                            "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.PARENT_CHILD_CARD_CAPABILITIES",
                                        Icon = "heroicons_outline:plus",
                                        Route = "/issuer/group-card-operation/parent-child-card-capabilities",
                                        Permission = "Issuer.GroupCardParentChildAbility.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.ACTIVATION",
                                        Icon = "heroicons_outline:check",
                                        Route = "/issuer/group-card-operation/activation",
                                        Permission = "Issuer.GroupCardActivation.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.DEACTIVATION",
                                        Icon = "heroicons_outline:x-mark",
                                        Route = "/issuer/group-card-operation/deactivation",
                                        Permission = "Issuer.GroupCardDeactivation.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.BLOCKING",
                                        Icon = "heroicons_solid:lock-closed",
                                        Route = "/issuer/group-card-operation/blocking",
                                        Permission = "Issuer.GroupCardBlock.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.UNBLOCKING",
                                        Icon = "heroicons_solid:lock-open",
                                        Route = "/issuer/group-card-operation/unblocking",
                                        Permission = "Issuer.GroupCardUnBlock.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.AGENCY_CHANGE",
                                        Icon = "heroicons_solid:pencil",
                                        Route = "/issuer/group-card-operation/agency-change",
                                        Permission = "Issuer.GroupCardChangeAgencies.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.TERMINAL-ASSIGN-TO-MARKET",
                                        Icon = "mat_solid:post_add",
                                        Route = "/issuer/group-card-operation/terminal-assign-to-market",
                                        Permission = "Issuer.GroupCardAllocateTerminalMarket.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.CHANGE_PRIMARY_PIN",
                                        Icon = "mat_solid:vpn_key",
                                        Route = "/issuer/group-card-operation/change-primary-pin",
                                        Permission = "Issuer.GroupCardPrimaryPassword.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.CHANGE_SECONDARY_PIN",
                                        Icon = "mat_solid:password",
                                        Route = "/issuer/group-card-operation/change-secondary-pin",
                                        Permission = "Issuer.GroupCardSecondryPassword.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.CHANGE_CONTACT",
                                        Icon = "mat_outline:contact_phone",
                                        Route = "/issuer/group-card-operation/change-contact",
                                        Permission = "Issuer.GroupCardContactInfo.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.CHANGE_CARD_GROUP",
                                        Icon = "mat_outline:speaker_group",
                                        Route = "/issuer/group-card-operation/change-card-group",
                                        Permission = "Issuer.GroupCardChangeCardGroup.View"
                                    },
                                    // new()
                                    // {
                                    //     Title = "تخصیص کارت به مارکت",
                                    //     Icon = "mat_outline:speaker_group",
                                    //     Route = "/issuer/group-card-operation/assign-cards-to-market"
                                    // }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.REPORTS",
                                Icon = "heroicons_outline:clipboard-document-list",
                                Permissions = new List<string>
                                {
                                    "Issuer.CardTransaction.View",
                                    "Issuer.CardTxn.View",
                                    "Issuer.ParentChild.View",
                                    "Issuer.cardTotalTransactionByCardGroupDate.View",
                                    "Issuer.cardTotalTransactionByCardGroupDateDaily.View",
                                    "Issuer.Cardrecharge.View",
                                    "Issuer.CardrechargeGroup.View",
                                    "Issuer.CardTxnFirstChargeBalance.View",
                                    "Issuer.CardIssuerSummary.View",
                                    "Issuer.CardTotalIssue.View",
                                    "Issuer.CardBalance.View",
                                    "Issuer.CardTotalBalance.View",
                                    "Issuer.DepositTransactionBalanceByCardNo.View",
                                    "Issuer.DepositTransactionBalanceByCardGroup.View",
                                    "Issuer.ProfitDeposit.View",
                                    "Issuer.CardActivity.View",
                                    "Issuer.CardTotalChargeByCardGroup.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS_TRANSACTION",
                                        Icon = "heroicons_outline:printer",
                                        Permissions = new List<string>
                                        {
                                            "Issuer.CardTransaction.View",
                                            "Issuer.CardTxn.View",
                                            "Issuer.ParentChild.View",
                                            "Issuer.cardTotalTransactionByCardGroupDate.View"
                                        },
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_TRANSACTIONS.CARD_TRANSACTION",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-transaction",
                                                Permission = "Issuer.CardTransaction.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_TRANSACTIONS.CARD_TXN",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-txn",
                                                Permission = "Issuer.CardTxn.View"
                                            },
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS_TRANSACTIONS.CARD_SUM_TRANSACTION",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-sum-transaction",
                                                Permission = "Issuer.ParentChild.View"
                                            },
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS_TRANSACTIONS.CARD-TOTAL-TRANSACTION-BY-CARD-GROUP-DATE",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/total-card-transactions-by-card-group",
                                                Permission = "Issuer.cardTotalTransactionByCardGroupDate.View"
                                            }
                                        }
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE",
                                        Icon = "heroicons_outline:printer",
                                        Permissions = new List<string>
                                        {
                                            "Issuer.cardTotalTransactionByCardGroupDateDaily.View",
                                            "Issuer.Cardrecharge.View",
                                            "Issuer.CardrechargeGroup.View",
                                            "Issuer.CardTxnFirstChargeBalance.View",
                                            "Issuer.CardTotalChargeByCardGroup.View"
                                        },
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE.CARD_TOTAL_TRANSACTION_BY_CARD_GROUP_DATE_DAILY",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/transaction-summary-by-day",
                                                Permission = "Issuer.cardTotalTransactionByCardGroupDateDaily.View"
                                            },
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE.CARD_TOTAL_CHARGE_BY_CARD_GROUP",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/charge-summary-by-card-group",
                                                Permission = "Issuer.CardTotalChargeByCardGroup.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE.CARD_RECHARGE",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-recharge",
                                                Permission = "Issuer.Cardrecharge.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE.CARD_RECHARGE_GROUP",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-recharge-summary-by-request",
                                                Permission = "Issuer.CardrechargeGroup.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE.VW_CARD_RECHARGE_GROUP",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-recharge-summary",
                                                Permission = "Issuer.CardrechargeGroup.View"
                                            },
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS_RECHARGE.CARD_TXN_FIRSTCHARGE_BALANCE",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/initial-recharge-transaction-card-balance",
                                                Permission = "Issuer.CardTxnFirstChargeBalance.View"
                                            }
                                        }
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS_CARD",
                                        Icon = "heroicons_outline:printer",
                                        Permissions = new List<string>
                                        {
                                            "Issuer.CardIssuerSummary.View",
                                            "Issuer.CardTotalIssue.View",
                                            "Issuer.CardBalance.View",
                                            "Issuer.CardTotalBalance.View"
                                        },
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_CARD.CARD_ISSUER_SUMMARY",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-issuance-summary",
                                                Permission = "Issuer.CardIssuerSummary.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_CARD.CARD_TOTAL_ISSUE",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-issuance-summary-by-category",
                                                Permission = "Issuer.CardTotalIssue.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_CARD.CARD_BALANCE",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-balance",
                                                Permission = "Issuer.CardBalance.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_CARD.CARD_TOTAL_BALANCE",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/balance-summary-by-category",
                                                Permission = "Issuer.CardTotalBalance.View"
                                            }
                                        }
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS_AGGREGATED",
                                        Icon = "heroicons_outline:printer",
                                        Permissions = new List<string>
                                        {
                                            "Issuer.DepositTransactionBalanceByCardNo.View",
                                            "Issuer.DepositTransactionBalanceByCardGroup.View"
                                        },
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title = "واریزی-تراکنش-سند... به‌ تفکیک کارت",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/deposit-transaction-balance-by-cardno",
                                                Permission = "Issuer.DepositTransactionBalanceByCardNo.View"
                                            },
                                            new()
                                            {
                                                Title = "واریزی-تراکنش-سند‌.. به تفکیک گروه کارت",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/deposit-transaction-balance-by-card-group",
                                                Permission = "Issuer.DepositTransactionBalanceByCardGroup.View"
                                            }
                                        }
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS_OTHER",
                                        Icon = "heroicons_outline:printer",
                                        Permissions = new List<string>
                                        {
                                            "Issuer.ProfitDeposit.View",
                                            "Issuer.CardActivity.View"
                                        },
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_OTHER.PROFIT_DEPOSITION",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/float-based-interest",
                                                Permission = "Issuer.ProfitDeposit.View"
                                            },
                                            new()
                                            {
                                                Title = "NAVIGATION.MENU_ITEM.REPORTS_OTHER.CARD_ACTIVITIES",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/card-activity",
                                                Permission = "Issuer.CardActivity.View"
                                            }
                                        }
                                    }
                                }
                            },
                
                            new NavigationElement
                            {
                                Title = "گزارشات درخواستی",
                                Icon = "heroicons_outline:document-chart-bar",
                                Route = "/issuer/reports-request"
                            },
                        }
                    }
                },
                new NavigationModule()
                {
                    Key = "Bnpl",
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.DASHBOARD",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/issuer/bnpl"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO",
                                Icon = "mat_solid:tune",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.LOYALTY_RULE",
                                        Icon = "heroicons_outline:information-circle",
                                        Route = "/issuer/bnpl/basic-info/loyalty-rules/feature-list"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CREDIT_FILE",
                                        Icon = "heroicons_outline:information-circle",
                                        Route = "/issuer/bnpl/basic-info/credit-file"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.CARD",
                                Icon = "heroicons_outline:credit-card",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD.ASSIGN_CREDIT",
                                        Icon = "feather:plus-square",
                                        Route = "/issuer/bnpl/operation-card/assign-credit"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT",
                                Icon = "heroicons_outline:clipboard-document-list",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.ACCOUNT_STATEMENT",
                                        Icon = "heroicons_outline:clipboard-document-list",
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_ACCOUNT_STATEMENT",
                                                Icon = "heroicons_outline:printer",
                                                Route = "/issuer/bnpl/reports/credit-account-statment"
                                            },
                                            new()
                                            {
                                                Title =
                                                    "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_ACCOUNT_STATEMENT_BY_CARD_GROUP",
                                                Icon = "heroicons_outline:printer",
                                                Route = "/issuer/bnpl/reports/credit-account-statment-by-card-group"
                                            }
                                        }
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_BILL_INSTALLMENT",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/issuer/bnpl/reports/credit-bill-installment"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_CARD_BALANCE",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/issuer/bnpl/reports/credit-card-balance"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "گزارشات درخواستی",
                                Icon = "heroicons_outline:document-chart-bar",
                                Route = "/issuer/bnpl/reports-request"
                            },
                        }
                    }
                },
                new NavigationModule()
                {
                    Key = "Loyalty",
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.DASHBOARD",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/loyalty"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CUSTOMERS",
                                Icon = "heroicons_outline:user",
                                Route = "/loyalty/customers"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CAMPAGINS",
                                Icon = "heroicons_outline:megaphone",
                                Route = "/loyalty/campaigns"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.LOYALTY_PROGRAM",
                                Icon = "heroicons_outline:user-group",
                                Route = "/loyalty/loyalty-programs"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.MARKET",
                                Icon = "heroicons_outline:shopping-bag",
                                Route = "/loyalty/partner"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.CUSTOMER_POINT_BALANCE",
                                Icon = "mat_outline:star_outline",
                                Route = "/loyalty/loyalty-reward"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.LOYALTY_RULE",
                                Icon = "heroicons_outline:information-circle",
                                Route = "/loyalty/loyalty-rules"
                            }
                        }
                    }
                },
                
                new NavigationModule()
                {
                    Key = "Customer",
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.DASHBOARD",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/customer"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO",
                                Icon = "mat_solid:tune",
                                Permissions = new List<string>
                                {
                                    "Customers.Countries.View", "Customers.Provinces.View", "Customers.Cities.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.COUNTRIES",
                                        Icon = "heroicons_outline:home",
                                        Route = "/customer/basic-info/countries",
                                        Permission = "Customers.Countries.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.PROVINCES",
                                        Icon = "heroicons_outline:home",
                                        Route = "/customer/basic-info/provinces",
                                        Permission = "Customers.Provinces.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CITIES",
                                        Icon = "heroicons_outline:home",
                                        Route = "/customer/basic-info/cities",
                                        Permission = "Customers.Cities.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.OPERATION",
                                Icon = "heroicons_outline:inbox-stack",
                                Permissions = new List<string>
                                {
                                    "Customers.Individual.GroupUpdate", "Customers.Individual.View",
                                    "Customers.Legal.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    // new()
                                    // {
                                    //     Title = "NAVIGATION.MENU_ITEM.OPERATION.IMPORT_CUSTOMERS",
                                    //     Icon = "mat_outline:group_add",
                                    //     Route = "/customer/operation/import-individual"
                                    // },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.OPERATION.UPDATE_CUSTOMERS",
                                        Icon = "mat_outline:edit",
                                        Route = "/customer/operation/update-group-individual",
                                        Permission = "Customers.Individual.GroupUpdate"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.OPERATION.INDIVIDUAL_CUSTOMERS",
                                        Icon = "mat_outline:person",
                                        Route = "/customer/operation/individual-customers",
                                        Permission = "Customers.Individual.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.OPERATION.LEGAL_CUSTOMERS",
                                        Icon = "mat_solid:person",
                                        Route = "/customer/operation/legal-customers",
                                        Permission = "Customers.Legal.View"
                                    }
                                }
                            }
                        }
                    }
                },
                new NavigationModule()
                {
                    Key = "Accounting",
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.DASHBOARD",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/accounting",
                                Permission = "Accounting"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO",
                                Icon = "heroicons_outline:list-bullet",
                                Permissions = new List<string>
                                {
                                    "Accounting.Branch.View",
                                    "Accounting.Heading.View",
                                    "Accounting.AccountTypes.View",
                                    "Accounting.DocumentTypes.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.BRANCHES",
                                        Icon = "heroicons_outline:list-bullet",
                                        Route = "/accounting/basic-info/branches",
                                        Permission = "Accounting.Branch.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.ACCOUNT_HEADINGS",
                                        Icon = "heroicons_outline:ellipsis-horizontal",
                                        Route = "/accounting/basic-info/account-headings",
                                        Permission = "Accounting.Heading.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.ACCOUNT_TYPES",
                                        Icon = "heroicons_outline:user-circle",
                                        Route = "/accounting/basic-info/account-types",
                                        Permission = "Accounting.AccountTypes.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.DOCUMENT_TYPES",
                                        Icon = "heroicons_outline:document-duplicate",
                                        Route = "/accounting/basic-info/document-types",
                                        Permission = "Accounting.DocumentTypes.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION",
                                Icon = "heroicons_outline:adjustments-horizontal",
                                Permissions = new List<string>
                                {
                                    "Accounting.OpenAccount.View",
                                    "Accounting.Funds.View",
                                    "Accounting.Documents.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION.ACCOUNTS",
                                        Icon = "heroicons_outline:user",
                                        Route = "/accounting/bank-accounts/accounts",
                                        Permission = "Accounting.OpenAccount.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION.FUNDS",
                                        Icon = "heroicons_outline:banknotes",
                                        Route = "/accounting/bank-accounts/funds",
                                        Permission = "Accounting.Funds.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION.DOCUMENTS",
                                        Icon = "heroicons_outline:document-duplicate",
                                        Route = "/accounting/bank-accounts/documents",
                                        Permission = "Accounting.Documents.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.REPORTS",
                                Permissions = new List<string>
                                {
                                    "Accounting.Reports.DocumentDetail",
                                    "Accounting.Reports.AccountTurnover",
                                    "Accounting.Reports.FundDocument",
                                    "Accounting.Reports.ChargeFund"
                                },
                                Icon = "heroicons_outline:clipboard-document-list",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.ACCOUNTING_REPORT.DOCUMENT_DETAIL",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/document-detail",
                                        Permission = "Accounting.Reports.DocumentDetail"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.ACCOUNTING_REPORT.ACCOUNT_TURNOVER",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/account-turnover",
                                        Permission = "Accounting.Reports.AccountTurnover"
                                    },
                                    new()
                                    {
                                        Title = "گزارش اسناد صندوق",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/fund-document",
                                        Permission = "Accounting.Reports.FundDocument"
                                    },
                                    new()  {
                                        Title = "گزارش شارژ صندوق",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/charge-fund",
                                        Permission = "Accounting.Reports.ChargeFund"
                                    },
                                 
                                }
                            },
                            new NavigationElement
                            {
                                Title = "گزارشات درخواستی",
                                Icon = "heroicons_outline:document-chart-bar",
                                Route = "/accounting/reports-request",
                                Permission = "Issuer.Reports.RequestReports"
                            },
                        }
                    }
                },
                new NavigationModule()
                {
                    Key = "Acquirer",
                
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "داشبورد",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/acquirer",
                                Permission = "Acquirer"
                            },
                            new NavigationElement
                            {
                                Title = "اطلاعات پایه",
                                Icon = "mat_solid:tune",
                                Permissions = new List<string>
                                {
                                    "Acquirer.IndividualCustomer.View", "Acquirer.Mmc.View",
                                    "Acquirer.Message.View", "Acquirer.Bank.View",
                                    "Acquirer.Company.View", "Acquirer.Branch.View",
                                    "Acquirer.CardGroup.View", "Acquirer.ChargeRepoThreshold.View",
                                    "Acquirer.TerminalGroup.View", "Acquirer.Employer.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "مشتری حقیقی", Icon = "mat_outline:person",
                                        Route = "/acquirer/basic-info/customer",
                                        Permission = "Acquirer.IndividualCustomer.View"
                                    },
                                    new()
                                    {
                                        Title = "کارفرما", Icon = "mat_outline:work",
                                        Route = "/acquirer/basic-info/employer",
                                        Permission = "Acquirer.Employer.View"
                                    },
                                    new()
                                    {
                                        Title = "صنف", Icon = "mat_outline:category",
                                        Route = "/acquirer/basic-info/mcc",
                                        Permission = "Acquirer.Mmc.View"
                                    },
                                    new()
                                    {
                                        Title = "پیام", Icon = "mat_outline:message",
                                        Route = "/acquirer/basic-info/message",
                                        Permission = "Acquirer.Message.View"
                                    },
                                    new()
                                    {
                                        Title = "بانک ها",
                                        Icon = "mat_outline:account_balance",
                                        Route = "/acquirer/basic-info/banks", Permission = "Acquirer.Bank.View"
                                    },
                                    new()
                                    {
                                        Title = "شرکت ها",
                                        Icon = "mat_outline:business",
                                        Route = "/acquirer/basic-info/company",
                                        Permission = "Acquirer.Company.View"
                                    },
                                    new()
                                    {
                                        Title = "شعبه ها", Icon = "mat_outline:store",
                                        Route = "/acquirer/basic-info/branches",
                                        Permission = "Acquirer.Branch.View"
                                    },
                                    new()
                                    {
                                        Title = "گروه کارت",
                                        Icon = "heroicons_outline:credit-card",
                                        Route = "/acquirer/basic-info/card-group",
                                        Permission = "Acquirer.CardGroup.View"
                                    },
                                    new()
                                    {
                                        Title = "آستانه مخزن شارژ",
                                        Icon = "mat_outline:tune",
                                        Route = "/acquirer/basic-info/charge-repository-threshold",
                                        Permission = "Acquirer.ChargeRepoThreshold.View"
                                    },
                                    new()
                                    {
                                        Title = "گروه پایانه ها",
                                        Icon = "mat_outline:credit_card",
                                        Route = "/acquirer/basic-info/terminal-group",
                                        Permission = "Acquirer.TerminalGroup.View"
                                    },
                                    new()
                                    {
                                        Title = "تنظیمات FTP",
                                        Icon = "mat_outline:settings_ethernet",
                                        Route = "/acquirer/basic-info/FTP",
                                        Permission = "Acquirer"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "پذیرندگی",
                                Icon = "heroicons_outline:clipboard-document-list",
                                Permissions = new List<string>
                                {
                                    "Acquirer.Merchant.View", "Acquirer.Terminal.View", "Acquirer.Settlement.View",
                                    "Acquirer.FIT.View", "Acquirer.BankAccount.View", "Acquirer.BlackListVersion.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "پذیرندگان", Icon = "mat_outline:storefront",
                                        Route = "/acquirer/merchant/merchants",
                                        Permission = "Acquirer.Merchant.View"
                                    },
                                    new()
                                    {
                                        Title = "پایانه ها", Icon = "mat_outline:point_of_sale",
                                        Route = "/acquirer/merchant/terminals",
                                        Permission = "Acquirer.Terminal.View"
                                    },
                                    new()
                                    {
                                        Title = "مدل تسهیم/تخفیف", Icon = "mat_outline:payments",
                                        Route = "/acquirer/merchant/settlement-model",
                                        Permission = "Acquirer.Settlement.View"
                                    },
                                    new()
                                    {
                                        Title = "مجوز FIT", Icon = "mat_outline:request_quote",
                                        Route = "/acquirer/merchant/fit",
                                        Permission = "Acquirer.FIT.View"
                                    },
                                    new()
                                    {
                                        Title = "حساب ها",
                                        Icon = "mat_outline:account_balance_wallet",
                                        Route = "/acquirer/merchant/bank-account",
                                        Permission = "Acquirer.BankAccount.View"
                                    },
                                    new()
                                    {
                                        Title = "لیست نسخه سیاه پایانه ها", Icon = "mat_outline:block",
                                        Route = "/acquirer/merchant/blacklist-version",
                                        Permission = "Acquirer.BlackListVersion.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "عملیات گروهی",
                                Icon = "heroicons_outline:rectangle-group",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "تخصیص پایانه به گروه پایانه",
                                        Icon = "heroicons_outline:rectangle-stack",
                                        Route = "/acquirer/group-operation/assign-terminal-to-terminal-group"
                                    },
                                }
                            },
                            // new NavigationElement()
                            // {
                            //     Title = "باز پرداخت وجه",
                            //     Icon = "mat_outline:replay",
                            //     Permissions = new List<string>
                            //     {
                            //         "Acquirer"
                            //     },
                            //     Children = new List<NavigationElement>
                            //     {
                            //         new()
                            //         {
                            //             Title = "باز پرداخت وجه (refund)",
                            //             Icon = "mat_outline:replay",
                            //             Route = "/acquirer/refunds/refund",
                            //             Permission = "Acquirer"
                            //         },
                            //     }
                            // },
                            new NavigationElement
                            {
                                Title = "گزارشات",
                                Icon = "heroicons_outline:clipboard-document-list",
                
                                Permissions = new List<string>
                                {
                                    "Acquirer.AllTransactionReport.View",
                                    "Acquirer.RiskAlertReport.View",
                                    "Acquirer.IntTxnReport.View",
                                    "Acquirer.TransactionSummaryReport.View",
                                    "Acquirer.VoucherReport.ChargeSell"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "گزارش تراکنش کل",
                                        Icon = "mat_outline:receipt_long", Route = "/acquirer/reports/all-transactions",
                                        Permission = "Acquirer.AllTransactionReport.View"
                                    },
                                    new()
                                    {
                                        Title = "هشدار پایانه",
                                        Icon = "mat_outline:warning", Route = "/acquirer/reports/risk-alerts",
                                        Permission = "Acquirer.RiskAlertReport.View"
                                    },
                                    new()
                                    {
                                        Title = "int txn",
                                        Icon = "mat_outline:language", Route = "/acquirer/reports/int-txn",
                                        Permission = "Acquirer.IntTxnReport.View"
                                    },
                                    new()
                                    {
                                        Title = "گزارش سر جمع",
                                        Icon = "mat_outline:assessment",
                                        Route = "/acquirer/reports/transaction-summary",
                                        Permission = "Acquirer.TransactionSummaryReport.View"
                                    },
                                    new()
                                    {
                                        Title = "شارژ فروش رفته",
                                        Icon = "mat_outline:sim_card", Route = "/acquirer/reports/charge-sell",
                                        Permission = "Acquirer.VoucherReport.ChargeSell"
                                    },
                                    // new NavigationElement
                                    // {
                                    //     Title = "باز پرداخت وجه",
                                    //     Icon = "heroicons_outline:receipt-refund",
                                    //     Permissions = new List<string>()
                                    //     {
                                    //         "Acquirer",
                                          
                                    //     },
                                    //     Children = new List<NavigationElement>
                                    //     {
                                    //         new()
                                    //         {
                                    //             Title = "تراکنش های باز پرداخت وجه",
                                    //             Icon = "heroicons_outline:document-chart-bar",
                                    //             Route = "/acquirer/reports/refund/refund-txn",
                                    //             Permission = "Acquirer"
                                    //         },
                                    //     }
                                    // },
                                    
                                    // new()
                                    // {
                                    //     Title = "فرم 9",
                                    //     Icon = "mat_outline:receipt_long", Route = "/acquirer/reports/form9",
                                    //     Permission = "Acquirer.Form9.View"
                                    // }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "گزارش های درخواستی",
                                Icon = "heroicons_outline:document-chart-bar",
                                Route = "/acquirer/reports-request",
                            },
                        }
                    }
                },
                new NavigationModule()
                {
                    Key = "Security",
                    NavigationElement = new NavigationElement
                    {
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.DASHBOARD",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/security",
                                Permission = "Security"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.USERS",
                                Icon = "heroicons_outline:user",
                                Route = "/security/users",
                                Permission = "Security.Users.View"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.ROLES",
                                Icon = "heroicons_solid:user",
                                Route = "/security/roles",
                                Permission = "Security.Roles.View"
                            }
                        }
                    }
                }
            }
        };
    }
}