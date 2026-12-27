namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Merchants;

public static class TerminalContextMenuDetailFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:TerminalDetail",
            Enabled = true,
           
            ColumnConfigs = Columns(),
       
        };
    }

    // ----- Searchbox Field Builders -----

    
    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
{
    new ColumnConfig
    {
        Key = "termUId",
        DisplayName = "شناسه پایانه",
    },
    new ColumnConfig
    {
        Key = "number",
        DisplayName = "شماره پایانه",
    },
    new ColumnConfig
    {
        Key = "settlementType",
        DisplayName = "تعداد روز تسویه",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "settlementTypeTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "bankAccount.accountNumber",
        DisplayName = "شماره حساب",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "employer.id",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "employer.persianTitle",
        DisplayName = "کارفرما",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "iban",
        DisplayName = "شماره شبا (IBAN)",
    },
    new ColumnConfig
    {
        Key = "isHot",
        DisplayName = "وضعیت",
        Pipe = "active-inactive",
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.isMultiAccount",
        DisplayName = "چند حسابی",
        Pipe = "yes-no",
    },
    new ColumnConfig
    {
        Key = "merchant.number",
        DisplayName = "شماره پذیرنده",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "merchant.persianName",
        Sortable = false,
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "merchant.latinName",
        Sortable = false,
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "merchant.mcc.persianTitle",
        Sortable = false,
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "persianTitle",
        DisplayName = "نام پایانه",
    },
    new ColumnConfig
    {
        Key = "merchant.zipCode",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "merchant.tel1",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.fax",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "project.id",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "project.persianTitle",
        DisplayName = "پروژه",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "project.latinTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "switchId",
        DisplayName = "کد سوییچ",
    },
    new ColumnConfig
    {
        Key = "terminalCapability.currentSerialNumber",
        DisplayName = "شماره سریال",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.providerId",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.voucherPoolId",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.txnContactInfo.id",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.txnContactInfo.apnName",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.purchaseWithIDFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.purchaseWithIDOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.purchaseFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.purchaseOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.balanceFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.balanceOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.thirdPartyFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.thirdPartyOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.billFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.billOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.chargeGroupFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.chargeGroupOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.topUpFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.topUpOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.voucherFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.voucherOrder",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.shiftFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapability.pcFlag",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.id",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.shaparakRequestPriority",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.allowCancelTxn",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.isPcPosOnly",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.nfcMana",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.nfcRightel",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.tmsTryCount",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.showTaxInRec",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.activeTotalMenu",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.connectToScale",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.qrCapability",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.walletCharge",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.walletEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.walletTopupCharge",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.walletSingleCharge",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.showClubSettle",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.autoPurchaseEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.purchaseWithId",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.purchaseEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.walletGroupCharge",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.allowReverseTxn",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.allowChargeBack",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.allowBlockAccount",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.pinPadEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.userRequest",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.balanceEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.billEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.chargeEnbaled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.shetabEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.serviceEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.refundEnabled",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.pcPosMode",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.pcPosMedia",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.pcPosMediaTitle",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.pcposFreePurchase",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.ackEnable",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.pcposSharedAccount",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.noSendPlainCard",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspPurchaseLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspPinChargeLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspSendChargePinLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspBalanceLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspReportLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspSendBalanceLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspmciLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspBillLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.ssptciLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalCapabilities.sspTopupLicence",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalGroup.persianTitle",
        DisplayName = "گروه پایانه",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "terminalGroup.id",
        Sortable = false,
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalGroup.latinTitle",
        Sortable = false,
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "terminalPSPBranch.id",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalPSPBranch.persianTitle",
        DisplayName = "شعبه",
        Sortable = false,
    },
    new ColumnConfig
    {
        Key = "terminalPSPBranch.latinTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalType",
        DisplayName = "نوع پایانه",
    },
    new ColumnConfig
    {
        Key = "merchant.website",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.minTransactionAmmount",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.maxTransactionAmmount",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "merchant.city.persianTitle",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "merchant.isActive",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "merchant.addressFa",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.id",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.nationalCodeNumber",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.individualCustomer.persianFirstName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.individualCustomer.persianLastName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.individualCustomer.latinFirstName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.individualCustomer.latinLastName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.individualCustomer.fatherName",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.legalCustomer.companyPersianTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.legalCustomer.companyLatinTitle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.legalCustomer.companyCodeNumber",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "merchant.customer.legalCustomer.establishmentDate",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "fitId",
        Visibility = false,
    },
    new ColumnConfig
    {
        Key = "marketType",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "taxUniqueCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "description",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "yaranePurchase",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "autoSettle",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.disableIPG",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.ipgJustToken",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.ipAddress1",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.ipAddress2",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.ipAddress3",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.ipAddress4",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.webSiteUrl",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.webSitePort",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.callBackUrl",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.callBackPort",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalIPGInfo.allowSendPaymentTxn",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalInformations.zipCode",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalInformations.telNumber",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalInformations.address",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalQrConfig.activePassword",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalQrConfig.walletType",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalQrConfig.qrOperation",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalQrConfig.txnReceiveType",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalQrConfig.txnConfirmType",
        Visibility = false
    },
    new ColumnConfig
    {
        Key = "terminalQrConfig.waitTime",
        Visibility = false
    },
};
}