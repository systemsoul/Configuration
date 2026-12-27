using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Infrastructure.Strategies.Navigation;

public class BNPLPnaNavigationStrategy : IClientNavigationStrategy
{
    public string ClientName => "BNPLPna";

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
                                    "Issuer.Segments.View",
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
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.SEGMENT",
                                        Icon = "feather:trello",
                                        Route = "/issuer/basic-info/segment",
                                        Permission = "Issuer.Segments.View"
                                    },
                                    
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
                                    "Issuer.cardTotalTransactionByCardGroupDate.View"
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
                                    }
                                }
                            }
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
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CARD_GROUP",
                                        Icon = "heroicons_outline:credit-card",
                                        Route = "/issuer/basic-info/card-group",
                                        
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.SEGMENT",
                                        Icon = "feather:trello",
                                        Route = "/issuer/basic-info/segment",
                                       
                                    },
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
                                {new()
                                    {
                                        Title = "اقساط صورت حساب مشتری",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/issuer/bnpl/reports/customer-statement-installments"
                                    },new()
                                    {
                                        Title = "گزارش اعتبار مشتری",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/issuer/bnpl/reports/customer-credit-report"
                                    },new()
                                    {
                                        Title = "گزارش خرید های انجام شده مشتری",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/issuer/bnpl/reports/customer-purchase-report"
                                    },
                                   
                                            new()
                                            {
                                                Title =
                                                    "گزارش صورت حساب اعتباری",
                                                Icon = "heroicons_outline:printer",
                                                Route = "/issuer/bnpl/reports/credit-account-statment"
                                            },
                                            // new()
                                            // {
                                            //     Title =
                                            //         "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_ACCOUNT_STATEMENT_BY_CARD_GROUP",
                                            //     Icon = "heroicons_outline:printer",
                                            //     Route = "/issuer/bnpl/reports/credit-account-statment-by-card-group"
                                            // }
                                        
                                    
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_BILL_INSTALLMENT",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/issuer/bnpl/reports/credit-bill-installment"
                                    },
                                    // new()
                                    // {
                                    //     Title = "NAVIGATION.MENU_ITEM.REPORTS.BNPL_REPORT.CREDIT_CARD_BALANCE",
                                    //     Icon = "heroicons_outline:printer",
                                    //     Route = "/issuer/bnpl/reports/credit-card-balance"
                                    // },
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
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.COUNTRIES",
                                        Icon = "heroicons_outline:home",
                                        Route = "/customer/basic-info/countries"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.PROVINCES",
                                        Icon = "heroicons_outline:home",
                                        Route = "/customer/basic-info/provinces"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.CITIES",
                                        Icon = "heroicons_outline:home",
                                        Route = "/customer/basic-info/cities"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.OPERATION",
                                Icon = "heroicons_outline:inbox-stack",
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
                                        Route = "/customer/operation/update-group-individual"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.OPERATION.INDIVIDUAL_CUSTOMERS",
                                        Icon = "mat_outline:person",
                                        Route = "/customer/operation/individual-customers"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.OPERATION.LEGAL_CUSTOMERS",
                                        Icon = "mat_solid:person",
                                        Route = "/customer/operation/legal-customers"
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
                                Route = "/accounting"
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.BASIC_INFO",
                                Icon = "heroicons_outline:list-bullet",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.BRANCHES",
                                        Icon = "heroicons_outline:list-bullet",
                                        Route = "/accounting/basic-info/branches"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.ACCOUNT_HEADINGS",
                                        Icon = "heroicons_outline:ellipsis-horizontal",
                                        Route = "/accounting/basic-info/account-headings"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.ACCOUNT_TYPES",
                                        Icon = "heroicons_outline:user-circle",
                                        Route = "/accounting/basic-info/account-types"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.BASIC_INFO.DOCUMENT_TYPES",
                                        Icon = "heroicons_outline:document-duplicate",
                                        Route = "/accounting/basic-info/document-types"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION",
                                Icon = "heroicons_outline:adjustments-horizontal",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION.ACCOUNTS",
                                        Icon = "heroicons_outline:user",
                                        Route = "/accounting/bank-accounts/accounts"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION.FUNDS",
                                        Icon = "heroicons_outline:banknotes",
                                        Route = "/accounting/bank-accounts/funds"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.ACCOUNTING_OPERATION.DOCUMENTS",
                                        Icon = "heroicons_outline:document-duplicate",
                                        Route = "/accounting/bank-accounts/documents"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.REPORTS",
                                Icon = "heroicons_outline:clipboard-document-list",
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.ACCOUNTING_REPORT.DOCUMENT_DETAIL",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/document-detail"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.REPORTS.ACCOUNTING_REPORT.ACCOUNT_TURNOVER",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/account-turnover"
                                    },
                                    new()
                                    {
                                        Title = "گزارش اسناد صندوق",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/fund-document"
                                    },
                                    new()  {
                                        Title = "گزارش شارژ صندوق",
                                        Icon = "heroicons_outline:printer",
                                        Route = "/accounting/report/charge-fund"
                                    },
                                    // new NavigationElement
                                    // {
                                    //     Title = "گزارش درخواستی",
                                    //     Icon = "heroicons_outline:document-chart-bar",
                                    //     Route = "/accounting/reports-request",
                                    //     Permission = "Issuer.Reports.RequestReports"
                                    // },
                                }
                            }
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
            }
        };
    }
}