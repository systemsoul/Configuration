# Configuration framework

## Solution و پروژه‌ها

`Configuration.sln` شامل پنج پروژه جدا است و هر پروژه همچنان `net8.0` است.
قاعده namespaceها `Configuration.<ProjectName>` است:
`Configuration.Contracts`، `Configuration.Domain`، `Configuration.Application`،
`Configuration.Infrastructure` و `Configuration.Presentation`.
AssemblyName خروجی API همچنان `Intek-BackofficeConfig` است.

| پروژه | مسئولیت |
| --- | --- |
| `Contracts/Contracts.csproj` | Shared Kernel و DTOهای API |
| `Domain/Domain.csproj` | گراف دامنه و entityهای persistence |
| `Application/Application.csproj` | ports و use caseها؛ بدون dependency به EF Core |
| `Infrastructure/Infrastructure.csproj` | EF Core context، SQL Server adapters، resolver و seed |
| `Presentation/Presentation.csproj` | میزبان Web API و composition root |

جهت وابستگی مجاز:

```text
Contracts <- Domain <- Application <- Infrastructure <- Presentation
```

## SQL Server persistence

`ConfigurationDbContext` از **EF Core 8.0.20** و provider **SQL Server** استفاده می‌کند.
جداول اصلی عبارت‌اند از:

- `ConfigurationPsps` و `ConfigurationServices`
- `ConfigurationPspServices` و `ConfigurationModules`
- `ConfigurationFeatureDefinitions` و `ConfigurationPspFeatures`
- `ConfigurationNavigations`

تعریف فیچر جدا از انتساب آن به PSP نگهداری می‌شود. بنابراین فیچرهای مشترک و
customization مختص PSP با هم سازگارند. اگر `ConfigurationJson` در انتساب-null باشد،
تعریف مشترک استفاده می‌شود. داده‌های polymorphic مانند فرم، validatorها، search-box،
column و payload extension به صورت JSON در ستون‌های `nvarchar(max)` ذخیره می‌شوند؛
`ConfigurationJsonSerializer` discriminatorهای نوع را هنگام خواندن بازسازی می‌کند.

مهاجرت اولیه در:

```text
Infrastructure/Persistence/Migrations/20261227000000_InitialConfiguration.cs
Infrastructure/Persistence/Migrations/20261227000000_InitialConfiguration.Designer.cs
```

و model snapshot در پوشه همان migration قرار دارد. seed اولیه نسخه‌دار و embedded
است:

```text
Infrastructure/Persistence/Seed/configuration-seed.json
```

این snapshot شامل **169 تعریف فیچر** (شامل تعریف‌های بدون انتساب)، **5 PSP**،
**298 انتساب فیچر** (168 تعریف ارجاع‌شده) و **5 navigation tree** است. دو override
اختصاصی PEC advanced search و PNA search نیز حفظ شده‌اند. seed idempotent است و
صف‌های موجود را در هر startup بازنویسی نمی‌کند.

## اجرا و connection string

هیچ credential یا connection string تولیدی در repository ثبت نشده است. برای اتصال
به SQL Server یکی از این تنظیمات را بدهید:

```bash
export ConnectionStrings__Configuration='your-sql-server-connection-string'
# یا در appsettings.json:
# "ConnectionStrings": { "Configuration": "your-sql-server-connection-string" }
```

وقتی connection string تنظیم شود، `Program.cs` به طور پیش‌فرض migrationها را اعمال
و seed را اجرا می‌کند. برای اعمال دستی در deployment pipeline می‌توان:

```json
"Database": { "AutoInitialize": false }
```

را تنظیم کرد. برای تولید/اعمال migration با ابزار `dotnet-ef`:

```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Presentation/Presentation.csproj
```

این دستور فقط schema را اعمال می‌کند. seed همراه با migration در startup اجرا
می‌شود؛ اگر `AutoInitialize=false` باشد، initializer/seeder باید جداگانه در pipeline
فراخوانی شود. برای seed خودکار می‌توان `AutoInitialize=true` را هنگام startup فعال کرد.

`Settings:Client` همان رفتار قبلی را برای route ستون‌ها حفظ می‌کند؛ مثال:

```bash
export Settings__Client=BNPLPna
```

## جریان API

```text
/api/configs/{client}
  -> ConfigurationController
  -> IConfigProvider / ConfigProvider (Application)
  -> IConfigurationCatalog / DatabaseConfigurationCatalog (Infrastructure)
  -> IConfigurationResolver / ConfigurationResolver
  -> IPspMetadataProvider / DatabasePspMetadataProvider
  -> ConfigCustomizationService
  -> همان DTO و route قبلی
```

`/api/navigations/{client}` از `DatabaseNavigationProvider` و `/api/columns/{featureKey}`
از configuration ذخیره‌شده استفاده می‌کند. مسیرها و مقایسه case-insensitive clientها
حفظ شده‌اند.

## سه مفهوم جدا

1. **Feature Configuration** — `Contracts/Models/FeatureConfiguration.cs`
2. **Feature Extension** — `Contracts/Models/FeatureExtension.cs`
3. **Configuration Resolver** — `Application/Configuration/IConfigurationResolver.cs`
   و `Infrastructure/Configuration/ConfigurationResolver.cs`

`FeatureAffect` فقط برای سازگاری با کدهای خارجی نگه داشته شده است؛ مسیر فعال از
`FeatureExtension` و `ConfigurationResolver` استفاده می‌کند. metadata داخلی `Affects`
و `Extensions` با `JsonIgnore` علامت‌گذاری شده‌اند تا به payload API اضافه نشوند.

## داده‌های حذف‌شده از کد

کاتالوگ‌های در-memory، factoryهای سخت‌کد شده و navigation strategies قدیمی از پروژه
runtime حذف شده‌اند. داده اولیه تنها در seed versioned بالا قرار دارد. دو ارجاع
ناموجود `CardIssuanceFeature.CreateCardIssuanceFeature` و
`CardIssuanceFeature.CreateParentChildFeature` در PEC طبق تصمیم کاربر وارد seed
نشده‌اند.

## اعتبارسنجی

- seed-only reconstruction و تمام configuration/navigation baselines برای پنج client
  با نتیجه یکسان مقایسه شدند.
- EF smoke test: 5 PSP، 8 service، 20 PSP-service، 20 module، 169 definition،
  298 assignment و 5 navigation؛ اجرای مجدد seed بدون تغییر تعداد rows.
- controller smoke test: همه routeهای config/navigation پنج client، سه route ستون و
  Swagger JSON/UI پاسخ `200` و JSON معادل baseline دادند.
- round-trip تمام ۱۶۹ definition و payloadهای AddField، AddContextAction،
  ModifyValidator و FeatureAffect بدون تغییر نتیجه انجام شد.
- migration Designer هفت entity target را ساخت؛ snapshot از نظر جدولها،
  propertyها و foreign keyها با مدل runtime بررسی شد و عملیات Up/Down و اجرای
  مجدد seed بدون خطا بودند.
- یک build کامل پنج پروژه در validation copy با SDK .NET 10 و sourceهای EF Core
  8.0.20 Core/Relational/InMemory انجام شد؛ provider SQL Server در این محیط با
  stand-in compile-only استفاده شد و تست integration روی SQL Server انجام نشده است.
  برای تأیید نهایی، restore/build واقعی `net8.0` و تست روی SQL Server در محیطی که
  NuGet و SQL Server در دسترس باشند لازم است.
