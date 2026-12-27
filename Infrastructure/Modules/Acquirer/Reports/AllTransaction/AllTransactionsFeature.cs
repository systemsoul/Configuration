namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public static class AllTransactionsFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:AllTransactions",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                
                CreateFromBusinessDate(),
                CreateToBusinessDate(),
                CreateFromServerDate(),
                CreateToServerDate(),
                CreateSTerminalNo(),
                CreatePTerminalNo(),
                CreateResponseCodes(),
                CreatePMTI(),
                CreatePrCodeType(),
                CreateRRN(),
                CreateIssuerBin(),
                CreateFromPAmount(),
                CreateToPAmount(),
                CreateServiceCode(),
                CreateTxnSide(),
                CreatePan(),
                CreatePTraceNo(),
                CreateSTraceNo(),
                CreatePosCondtionCode(),
                CreateEmployerId(),
                CreatePspBranch(),
                CreateReverseStatusCode(),
                CreateSettlementStatusCode(),
            },
            ColumnConfigs = Columns(),
          
        };
    }

    // ----- Field Builders -----
    
    private static SearchBoxConfig CreateFromBusinessDate() => new()
    {
        Key = "businessDate",
        ControlName = "fromBusinessDate",
        Label = "از تاریخ (روز مالی)",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        IsDateRange = true,
        FilterType = "DateTime",
    };

    private static SearchBoxConfig CreateToBusinessDate() => new()
    {
        Key = "businessDate",
        ControlName = "toBusinessDate",
        Label = "تا تاریخ (روز مالی)",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        IsDateRange = true,
        FilterType = "DateTime",

    };

    private static SearchBoxConfig CreateFromServerDate() => new()
    {
        Key = "serverDateTime",
        ControlName = "fromServerDate",
        Label = "از تاریخ (سرور)",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        //RequireOneOfGroup = "ServerDateRangeFilter",
        IsDateRange = true,
        FilterType = "DateTime",
        ShowTime = true
    };

    private static SearchBoxConfig CreateToServerDate() => new()
    {
        Key = "serverDateTime",
        ControlName = "toServerDate",
        Label = "تا تاریخ (سرور)",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        //RequireOneOfGroup = "ServerDateRangeFilter",
        IsDateRange = true,
        FilterType = "DateTime",
        ShowTime = true,
    };

    private static SearchBoxConfig CreatePTerminalNo() => new()
    {
        Key = "pTerminalNo",
        Label = "پایانه سمت 1",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateSTerminalNo() => new()
    {
        Key = "sTerminalNo",
        Label = "پایانه سمت 2",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreatePMTI() => new()
    {
        Key = "pmti",
        Label = "MTI",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreatePrCodeType() => new()
    {
        Key = "pPrCode",
        Label = "نوع تراکنش",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    // private static SearchBoxConfig CreateProductCode() => new()
    // {
    //     Key = "productCode",
    //     Label = "کد محصول",
    //     ComponentType = "number",
    //     UseDirectiveValue = false,
    //     Operator = "eq",
    // };

    private static SearchBoxConfig CreateRRN() => new()
    {
        Key = "rrn",
        Label = "شماره مرجع پیگیری (RRN)",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateIssuerBin() => new()
    {
        Key = "issuerIIN",
        Label = "بین صادرکننده (Issuer BIN)",
        ComponentType = "number",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateFromPAmount() => new()
    {
        Key = "pAmount",
        ControlName = "fromAmount",
        Label = "از مبلغ",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "gte",
        FilterType = "number"
    };

    private static SearchBoxConfig CreateToPAmount() => new()
    {
        Key = "pAmount",
        ControlName = "toAmount",
        Label = "تا مبلغ",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "lte",
        FilterType = "number"
    };


    private static SearchBoxConfig CreateServiceCode() => new()
    {
        Key = "serviceCode",
        Label = "کد خدمت",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateTxnSide() => new()
    {
        Key = "txnSide",
        Label = "سمت",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreatePan() => new()
    {
        Key = "pan",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        UseDirectiveValue = true,
        Operator = "eq",
    };

    private static SearchBoxConfig CreatePTraceNo() => new()
    {
        Key = "pTraceNo",
        Label = "سریال تراکنش",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateSTraceNo() => new()
    {
        Key = "sTraceNo",
        Label = "کد رهگیری",
        ComponentType = "number",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreatePosCondtionCode() => new()
    {
        Key = "posCondtionCode",
        Label = "نوع پایانه",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateEmployerId() => new()
    {
        Key = "employer.id",
        Label = "کارفرما",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreatePspBranch() => new()
    {
        Key = "pspBranch.id",
        Label = "شعبه",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateReverseStatusCode() => new()
    {
        Key = "reverseStatusCode",
        Label = "برگشت",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };

    private static SearchBoxConfig CreateSettlementStatusCode() => new()
    {
        Key = "settlementStatusCode",
        Label = "وضعیت تسویه",
        ComponentType = "select",
        UseDirectiveValue = false,
        Operator = "eq"
    };  private static SearchBoxConfig CreateResponseCodes() => new()
    {
        Key = "responseCode",
        Label = "کد های پاسخ",
        ComponentType = "number-chips",
        UseDirectiveValue = false,
        Operator = "in",
        FilterType = "number"
    };
    


   private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
{
    // ----- Visible Columns -----
    new ColumnConfig
    {
        Key = "id",
        DisplayName = "شناسه",
    },
    new ColumnConfig
    {
        Key = "txnSide",
        DisplayName = "سمت",
    },
    new ColumnConfig
    {
        Key = "pmti",
        DisplayName = "ماهیت",
    },
    new ColumnConfig
    {
        Key = "pPrName",
        DisplayName = "نوع",
    },
    new ColumnConfig
    {
        Key = "serverDateTime",
        DisplayName = "زمان سرور",
        Pipe = "datetime"
    },
    new ColumnConfig
    {
        Key = "rrn",
        DisplayName = "شماره مرجع پیگیری (RRN)",
    },
    new ColumnConfig
    {
        Key = "pTerminalNo",
        DisplayName = "پایانه سمت 1",
    },
    new ColumnConfig
    {
        Key = "pAmount",
        DisplayName = "مبلغ اصلی",
        Pipe = "price"
    },
    new ColumnConfig
    {
        Key = "sAmount",
        DisplayName = "مبلغ با تخفیف",
        Pipe = "price"
    },
    new ColumnConfig
    {
        Key = "creditAmount",
        DisplayName = "مبلغ اعتبار",
    },
    new ColumnConfig
    {
        Key = "responseCode",
        DisplayName = "کد پاسخ",
    },
    new ColumnConfig
    {
        Key = "responseCodeObject.respPersianTitle",
        DisplayName = "عنوان کد پاسخ",
    },
    new ColumnConfig
    {
        Key = "terminalTitle",
        DisplayName = "پذیرنده",
    },
    new ColumnConfig
    {
        Key = "pTraceNo",
        DisplayName = "سریال تراکنش",
    },
    new ColumnConfig
    {
        Key = "sTraceNo",
        DisplayName = "کد رهگیری",
    },
    new ColumnConfig
    {
        Key = "panTruncated",
        DisplayName = "اختصاری کارت",
        Pipe = "ltr-number"
    },
    new ColumnConfig
    {
        Key = "merchantCode",
        DisplayName = "شماره پذیرنده",
    },
    new ColumnConfig
    {
        Key = "internalReasonCode",
        DisplayName = "کد علت داخلی",
    },
    new ColumnConfig
    {
        Key = "fwSwitchName",
        DisplayName = "سوییچ بعدی",
    },
    new ColumnConfig
    {
        Key = "sTerminalNo",
        DisplayName = "پایانه سمت 2",
    },
    new ColumnConfig
    {
        Key = "posCondtionCodeTitle",
        DisplayName = "نوع پایانه",
    },
    new ColumnConfig
    {
        Key = "serviceCode",
        DisplayName = "خدمت پرداخت",
    },
    new ColumnConfig
    {
        Key = "pAdditionalData",
        DisplayName = "داده دریافتی",
    },
    new ColumnConfig
    {
        Key = "businessDate",
        DisplayName = "روز مالی",
        Pipe = "date"
    },

   
};
}
