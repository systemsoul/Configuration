# Configuration framework

## Solution و پروژه‌ها

`Configuration.sln` شامل پنج پروژه جدا است. قاعده namespaceها `Configuration.<ProjectName>` است؛
مثلاً `Configuration.Contracts`، `Configuration.Domain`، `Configuration.Application`،
`Configuration.Infrastructure` و `Configuration.Presentation`.
AssemblyName خروجی API همچنان `Intek-BackofficeConfig` است.


| پروژه | مسئولیت |
| --- | --- |
| `Contracts/Contracts.csproj` | Shared Kernel و DTOهای API |
| `Domain/Domain.csproj` | گراف در-memory `Psp/Service/PspService/Module/Feature` |
| `Application/Application.csproj` | ports، use caseها و contractsهای Application |
| `Infrastructure/Infrastructure.csproj` | catalogs، resolver، feature factories و adapters |
| `Presentation/Presentation.csproj` | میزبان Web API، controllers و composition root |

جهت وابستگی مجاز:

```text
Contracts <- Domain <- Application <- Infrastructure <- Presentation
```

`Application` به `Infrastructure` یا `Presentation` وابسته نیست و هیچ database seam
یا Entity Framework dependency اضافه نشده است.

## اجرای API

```bash
dotnet run --project Presentation/Presentation.csproj
```

`Program.cs` و تنظیمات launch در پروژه `Presentation` قرار دارند و assembly خروجی
همچنان `Intek-BackofficeConfig` است.

## جریان configuration

```text
/api/configs/{client}
  -> Presentation/Controllers/ConfigurationController
  -> IConfigProvider / ConfigProvider (Application)
  -> IPspConfigurationCatalog.Build(client) (Infrastructure)
  -> IFeatureCatalog factory برای هر فیچر
  -> IConfigurationResolver / ConfigurationResolver
  -> IPspMetadataProvider برای metadata دامنه
  -> ConfigCustomizationService
  -> همان DTO و route قبلی
```

`Program.cs` با `AddInfrastructure` از پروژه Infrastructure ثبت DI را انجام می‌دهد.
`/api/navigations/{client}` و `/api/columns/{featureKey}` نیز routeهای قبلی را
حفظ کرده‌اند. `client` همان `Psp.Code` است و مقایسه clientها case-insensitive است.

## سه مفهوم جدا

1. **Feature Configuration** — `Contracts/Models/FeatureConfiguration.cs`
   تنظیمات اختصاصی فیچر: `FormConfig`، `ColumnConfigs` و `SearchBoxConfigs`.
2. **Feature Extension** — `Contracts/Models/FeatureExtension.cs`
   رابطه source/target و payload برای اعمال تنظیمات یک فیچر روی فیچر دیگر.
3. **Configuration Resolver** —
   `Application/Configuration/IConfigurationResolver.cs` در پروژه Application و
   `Infrastructure/Configuration/ConfigurationResolver.cs` در پروژه Infrastructure.

## کاتالوگ

- `Infrastructure/Configuration/FeatureCatalog.cs`: همه **169 factory فعال** فیچرها.
- `Infrastructure/Configuration/PspConfigurationCatalog.cs`: ترکیب **5 PSP** و
  **298 ارجاع فیچر**.
- `AssignCardsToMarket` در FeatureCatalog ثبت شده اما به PSP نسبت داده نشده است.
- `TestFeature` چون تمام فایل آن commented است، factory فعال محسوب نمی‌شود.
- دو ارجاع ناموجود `CardIssuanceFeature.CreateCardIssuanceFeature` و
  `CardIssuanceFeature.CreateParentChildFeature` در PEC طبق تصمیم کاربر حذف شده‌اند.

استراتژی‌های قدیمی configuration و `FeatureComposer` حذف شده‌اند. `FeatureAffect`
فقط برای سازگاری با کدهای قدیمی نگه داشته شده است؛ مسیر جدید از `FeatureExtension`
و `ConfigurationResolver` استفاده می‌کند. metadata داخلی `Affects` و `Extensions`
با `JsonIgnore` علامت‌گذاری شده‌اند تا به payload API اضافه نشوند.

## اعتبارسنجی فعلی

- tree-sitter-c-sharp: **242 فایل C#، بدون syntax error**.
- پنج پروژه در solution وجود دارد؛ هر فایل C# دقیقاً متعلق به یک پروژه است و
  گراف ProjectReferenceها بدون cycle است.
- بررسی استاتیک usingها: صفر unresolved و صفر forbidden cross-layer using.
- **169 تعریف، 298 ارجاع، 168 factory ارجاع‌شده، صفر ارجاع missing**.
- همه **172 ارجاع fully-qualified** به نوع/متد موجود در Infrastructure بررسی شده‌اند.
- **20 گروه PSP/module** با نسخه اولیه مقایسه شده‌اند؛ فقط دو حذف PEC موردخواست
  کاربر اعمال شده است.
- .NET SDK در محیط در دسترس نیست؛ بنابراین `dotnet build` و تست runtime انجام
  نشده است و سازگاری runtime API باید در CI یا محیط .NET تأیید شود.
