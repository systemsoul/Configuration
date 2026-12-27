using Intek_BackofficeConfig.Contracts.Models.Navigations;

namespace Intek_BackofficeConfig.Infrastructure.Strategies.Navigation;

public class PecNavigationStrategy : IClientNavigationStrategy
{
    public string ClientName => "PEC";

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
                                Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION",
                                Icon = "heroicons_outline:credit-card",
                                Permissions = new List<string>
                                {
                                    "Issuer.AdvancedSearch.View",
                                    "Issuer.IssueCards.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.ADVANCED_SEARCH",
                                        Icon = "material_twotone:manage_search",
                                        Route = "/issuer/card-operation/advanced-search",
                                        Permission = "Issuer.AdvancedSearch.View"
                                    },
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.CARD_OPERATION.CARD-ISSUE_REQUEST",
                                        Icon = "heroicons_outline:credit-card",
                                        Route = "/issuer/card-operation/card-issue-requests",
                                        // change Issue card to  IssueCards
                                        Permission = "Issuer.CardIssueRequest.View"
                                    }
                                }
                            },
                            new NavigationElement
                            {
                                Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION",
                                Icon = "heroicons_outline:wallet",
                                Permissions = new List<string>
                                {
                                    "Issuer.ChangeCardChargeEnable.View"
                                },
                                Children = new List<NavigationElement>
                                {
                                    new()
                                    {
                                        Title = "NAVIGATION.MENU_ITEM.GROUP_CARD_OPERATION.CHANGE_CARD_CHARGE_ENABLE",
                                        Icon = "heroicons_outline:plus",
                                        Route = "/issuer/group-card-operation/change-card-charge-enable",
                                        Permission = "Issuer.ChangeCardChargeEnable.View"
                                    }
                                }
                            },
                            
                            new NavigationElement()
                            {
                                Title = "لاگ",
                                Icon = "heroicons_outline:document-text",
                                Permissions = new List<string>(){"Issuer.ManaServiceErrorLog.View"},
                                Children = new List<NavigationElement>()
                                {
                                    new()
                                    {
                                        Title = "لاگ سرویس مانا",
                                        Icon = "heroicons_outline:document-text",
                                        Route = "/issuer/log/mana-log",
                                        Permission = "Issuer.ManaServiceErrorLog.View"
                                    }
                                }
                                
                            },
                            new NavigationElement()
                            {
                                Title = "گزارشات",
                                Icon = "heroicons_outline:clipboard-document-list",
                                Permissions = new List<string>{"Issuer.Reports.DailyDepositBalanceSummary"},
                                Children = new List<NavigationElement>()
                                {
                                    new()
                                    {
                                        Title = "گزارشات رسوب",
                                        Icon = "heroicons_outline:printer",
                                        Permissions = new List<string>
                                        {
                                          "Issuer.Reports.DailyDepositBalanceSummary"
                                        },
                                        Children = new List<NavigationElement>
                                        {
                                            new()
                                            {
                                                Title = "گزارش سرجمع رسوب روزانه",
                                                Icon = "heroicons_outline:clipboard-document-list",
                                                Route = "/issuer/reports/daily-deposit-balance-summary",
                                                Permission = "Issuer.Reports.DailyDepositBalanceSummary"
                                            },}} 
                                }
                            },
                            new NavigationElement
                            {
                                Title = "گزارش های درخواستی",
                                Icon = "heroicons_outline:document-chart-bar",
                                Route = "/issuer/reports-request",
                                Permission = "Issuer.Reports.RequestReports"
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