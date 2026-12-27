using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Infrastructure.Strategies.Navigation;

public class IranKishNavigationStrategy : IClientNavigationStrategy
{
    public string ClientName => "IRANKISH";

    public Contracts.Models.Navigations.Navigation Build()
    {
        return new Contracts.Models.Navigations.Navigation()
        {
            ClientName = ClientName,

            Modules = new List<NavigationModule>()
            {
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
                                        Title = "مشتری", Icon = "mat_outline:person",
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
                                    // new()
                                    // {
                                    //     Title = "تنظیمات FTP",
                                    //     Icon = "mat_outline:settings_ethernet",
                                    //     Route = "/acquirer/basic-info/FTP",
                                    //     Permission = "Acquirer"
                                    // }
                                    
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
                                    new()
                                    {
                                        Title = "فرم 9",
                                        Icon = "mat_outline:receipt_long", Route = "/acquirer/reports/form9",
                                        Permission = "Acquirer.Form9.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "گزارش های درخواستی",
                                Icon = "heroicons_outline:document-chart-bar",
                                Route = "/acquirer/reports-request",
                                Permission = "Acquirer.Reports.RequestReports"
                            },
                        }
                    }
                },
                new NavigationModule()
                {
                    Key = "Security",
                    NavigationElement = new NavigationElement()
                    {
                        Title = "Security",
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "داشبورد",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/security",
                                Permission = "Security"
                            },
                            new NavigationElement
                            {
                                Title = "کاربران",
                                Icon = "heroicons_outline:user",
                                Route = "/security/users",
                                Permission = "Security.Users.View"
                            },
                            new NavigationElement
                            {
                                Title = "نقش ها",
                                Icon = "heroicons_solid:user",
                                Route = "/security/roles",
                                Permission = "Security.Roles.View",
                            }
                        }
                    }
                }
                ,
                new NavigationModule()
                {
                    Key = "Notification",
                    NavigationElement = new NavigationElement()
                    {
                        Title = "Monitoring",
                        Children = new List<NavigationElement>()
                        {
                            new NavigationElement
                            {
                                Title = "داشبورد",
                                Icon = "heroicons_outline:squares-2x2",
                                Route = "/monitoring",
                                Permission = "Acquirer"
                            },
                            new NavigationElement()
                            {
                                Title = "مانیتورینگ",
                                Icon = "mat_outline:analytics",
                                Permissions = new List<string>
                                {
                                    "Acquirer"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "قالب پیامک",
                                        Icon = "mat_outline:message",
                                        Route = "/monitoring/message-template",
                                        Permission = "Acquirer"
                                    }, new()
                                    {
                                        Title = "کاربران",
                                        Icon = "mat_outline:people",
                                        Route = "/monitoring/users",
                                        Permission = "Acquirer"
                                    },
                                    // new()
                                    // {
                                    //     Title = "محدودیت ارسال پیامک",
                                    //     Icon = "mat_outline:sms",
                                    //     Route = "/acquirer/monitoring/message-limit",
                                    //     Permission = "Acquirer"
                                    // },
                                }
                            },
                        }
                    }
                }
            }
        };
    }
}