namespace Intek_BackofficeConfig.Infrastructure.Modules.Acquirer.Reports;

public static class IntTxnFeature
{
    public static Feature Create()
    {
        return new Feature
        {
            FeatureName = "Acquirer:IntTxn",
            Enabled = true,
            SearchBoxConfigs = new List<SearchBoxConfig>
            {
                CreateFromCreateOnDate(),
                CreateToCreateOnDate(),
                CreateTerminalNo(),
                CreatePan(),
                CreateSourceIp(),
                CreateDestinationIp(),
            },
            ColumnConfigs = Columns(),
        };
    }

    // ----- Field Builders -----

    private static SearchBoxConfig CreateFromCreateOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "fromCreateOnDate",
        Label = "از تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "gte",
        IsDateRange = true,
        FilterType = "DateTime"
    };

    private static SearchBoxConfig CreateToCreateOnDate() => new()
    {
        Key = "createdOn",
        ControlName = "toCreateOnDate",
        Label = "تا تاریخ",
        ComponentType = "date",
        UseDirectiveValue = false,
        Operator = "lte",
        IsDateRange = true,
        FilterType = "DateTime"
    };

    private static SearchBoxConfig CreateTerminalNo() => new()
    {
        Key = "terminalCode",
        Label = "شماره پایانه",
        ComponentType = "number",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreatePan() => new()
    {
        Key = "pan",
        Label = "شماره کارت",
        ComponentType = "cardNo",
        FilterType = "string",
        UseDirectiveValue = true,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateSourceIp() => new()
    {
        Key = "sourceIP",
        Label = "آی پی مبدا",
        ComponentType = "text",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static SearchBoxConfig CreateDestinationIp() => new()
    {
        Key = "destIP",
        Label = "آی پی مقصد",
        ComponentType = "text",
        FilterType = "string",
        UseDirectiveValue = false,
        Operator = "eq",
    };

    private static List<ColumnConfig> Columns() => new List<ColumnConfig>()
    {
        new ColumnConfig
        {
            Key = "id",
            DisplayName = "شناسه",
        },
        new ColumnConfig
        {
            Key = "createdOn",
            DisplayName = "تاریخ ثبت",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "terminalCode",
            DisplayName = "شماره پایانه",
        },
        new ColumnConfig
        {
            Key = "pan",
            DisplayName = "شماره کارت",
        },
        new ColumnConfig
        {
            Key = "amount",
            DisplayName = "مبلغ",
        },
        new ColumnConfig
        {
            Key = "traceNo",
            DisplayName = "کد رهگیری",
        },
        new ColumnConfig
        {
            Key = "mti",
            DisplayName = "کد ماهیت تراکنش اولیه",
        },
        new ColumnConfig
        {
            Key = "rrn",
            DisplayName = "شناسه مرجع",
        },
        new ColumnConfig
        {
            Key = "prCode",
            DisplayName = "کد پردازش",
        },
        new ColumnConfig
        {
            Key = "responseCode",
            DisplayName = "کد پاسخ",
        },
        
        new ColumnConfig
        {
            Key = "currency",
            DisplayName = "واحد ارزی",
        },

    
        new ColumnConfig
        {
            Key = "isRejected",
            DisplayName = "رد شده",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "sourceCallerId",
            DisplayName = "شماره تلفن مبدا",
        },
        new ColumnConfig
        {
            Key = "destCallerId",
            DisplayName = "شماره تلفن مقصد",
        },
        new ColumnConfig
        {
            Key = "sourceIP",
            DisplayName = "آی پی مبدا",
        },
        new ColumnConfig
        {
            Key = "destIP",
            DisplayName = "آی پی مقصد",
        },
        new ColumnConfig
        {
            Key = "sourceNII",
            DisplayName = "NII مبدا",
        },
        new ColumnConfig
        {
            Key = "destNII",
            DisplayName = "NII مقصد",
        },
        new ColumnConfig
        {
            Key = "sourcePort",
            DisplayName = "پورت مبدا",
        },
        new ColumnConfig
        {
            Key = "destPort",
            DisplayName = "پورت مقصد",
        },
        new ColumnConfig
        {
            Key = "sourceSwitchCode",
            DisplayName = "کد سوییچ مبدا",
        },
        new ColumnConfig
        {
            Key = "destSwitchCode",
            DisplayName = "کد سوییچ مقصد",
        },
        new ColumnConfig
        {
            Key = "tranCount",
            DisplayName = "TranCount",
        },
        new ColumnConfig
        {
            Key = "connectionTime",
            DisplayName = "زمان ارتباط",
        },
        new ColumnConfig
        {
            Key = "connectionType",
            DisplayName = "نوع ارتباط",
        },
        new ColumnConfig
        {
            Key = "appVersion",
            DisplayName = "نسخه برنامه",
        },
        new ColumnConfig
        {
            Key = "fingerMatch",
            DisplayName = "FingerMatch",
        },
        new ColumnConfig
        {
            Key = "fingerPrint",
            DisplayName = "FingerPrint",
        },
        new ColumnConfig
        {
            Key = "fingerPrintCheckSum",
            DisplayName = "FingerPrintCheckSum",
        },
        new ColumnConfig
        {
            Key = "devPrint",
            DisplayName = "DevPrint",
        },
        new ColumnConfig
        {
            Key = "header",
            DisplayName = "Header",
        },
        new ColumnConfig
        {
            Key = "headerSize",
            DisplayName = "HeaderSize",
        },
        new ColumnConfig
        {
            Key = "identifications",
            DisplayName = "Identifications",
        },
        new ColumnConfig
        {
            Key = "iin",
            DisplayName = "IIN",
        },
        new ColumnConfig
        {
            Key = "ipCategory",
            DisplayName = "IPCategory",
        },
        new ColumnConfig
        {
            Key = "ipFlags",
            DisplayName = "IPFlags",
        },
        new ColumnConfig
        {
            Key = "flags",
            DisplayName = "Flags",
        },
        new ColumnConfig
        {
            Key = "ipHeader",
            DisplayName = "IPHeader",
        },
        new ColumnConfig
        {
            Key = "ipHeaderSize",
            DisplayName = "ipHeaderSize",
        },
        new ColumnConfig
        {
            Key = "localDateTime",
            DisplayName = "زمان محلی",
            Pipe = "datetime"
        },
        new ColumnConfig
        {
            Key = "minRttUs",
            DisplayName = "MinRttUs",
        },
        new ColumnConfig
        {
            Key = "rttUs",
            DisplayName = "RttUs",
        },
        new ColumnConfig
        {
            Key = "mss",
            DisplayName = "MSS",
        },
        new ColumnConfig
        {
            Key = "mtu",
            DisplayName = "MTU",
        },
        new ColumnConfig
        {
            Key = "nodeId",
            DisplayName = "شناسه گره",
        },
        new ColumnConfig
        {
            Key = "payLoadSize",
            DisplayName = "PayLoadSize",
        },
        new ColumnConfig
        {
            Key = "pmtu",
            DisplayName = "PMTU",
        },
        new ColumnConfig
        {
            Key = "posSerial",
            DisplayName = "سریال پوز",
        },
        new ColumnConfig
        {
            Key = "poweredOnHours",
            DisplayName = "PoweredOnHours",
        },
        new ColumnConfig
        {
            Key = "proxyInvolved",
            DisplayName = "ProxyInvolved",
            Pipe = "yes-no"
            
        },
        new ColumnConfig
        {
            Key = "rcvWnd",
            DisplayName = "RcvWnd",
        },
        new ColumnConfig
        {
            Key = "rejectReasonCode",
            DisplayName = "RejectReasonCode",
        },
        new ColumnConfig
        {
            Key = "responseHeader",
            DisplayName = "ResponseHeader",
        },
        new ColumnConfig
        {
            Key = "responseHeaderSize",
            DisplayName = "ResponseHeaderSize",
        },
        new ColumnConfig
        {
            Key = "responsePayloadSize",
            DisplayName = "ResponsePayloadSize",
        },
        new ColumnConfig
        {
            Key = "sackPermitted",
            DisplayName = "SACKPermitted",
            Pipe = "yes-no"
        },
        new ColumnConfig
        {
            Key = "sequenceNumber",
            DisplayName = "SequenceNumber",
        },
        new ColumnConfig
        {
            Key = "sequences",
            DisplayName = "Sequences",
        },
        new ColumnConfig
        {
            Key = "sessionId",
            DisplayName = "SessionId",
        },
        new ColumnConfig
        {
            Key = "sndWnd",
            DisplayName = "SndWnd",
        },
        new ColumnConfig
        {
            Key = "synRetrans",
            DisplayName = "SynRetrans",
        },
        new ColumnConfig
        {
            Key = "tcpHeader",
            DisplayName = "TCPHeader",
        },
        new ColumnConfig
        {
            Key = "tcpHeaderSize",
            DisplayName = "TcpHeaderSize",
        },
        new ColumnConfig
        {
            Key = "tcpLength",
            DisplayName = "TcpLength",
        },
        new ColumnConfig
        {
            Key = "telCategory",
            DisplayName = "TelCategory",
        },
        new ColumnConfig
        {
            Key = "timeFromStart",
            DisplayName = "TimeFromStart",
        },
        new ColumnConfig
        {
            Key = "timeStamp",
            DisplayName = "TimeStamp",
        },
        new ColumnConfig
        {
            Key = "ttl",
            DisplayName = "TTL",
        },
        new ColumnConfig
        {
            Key = "urgents",
            DisplayName = "Urgents",
        },
        new ColumnConfig
        {
            Key = "windows",
            DisplayName = "Windows",
        },
        new ColumnConfig
        {
            Key = "windowScale",
            DisplayName = "WindowScale",
        },
        new ColumnConfig
        {
            Key = "windowSize",
            DisplayName = "WindowSize",
        },
        new ColumnConfig
        {
            Key = "ackNumber",
            DisplayName = "AckNumber",
        },
        new ColumnConfig
        {
            Key = "bRttMs",
            DisplayName = "BRttMs",
        },
        new ColumnConfig
        {
            Key = "dupAcksIn",
            DisplayName = "DupAcksIn",
        },
    };
}
