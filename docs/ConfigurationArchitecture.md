# Configuration framework

## لایه‌ها

```text
Presentation/Controllers
  -> Application/Services + Application/Ports
  -> Application/Configuration (application contracts)
  -> Infrastructure/Configuration (in-memory adapters and resolver)
  -> Infrastructure/Modules + Infrastructure/Strategies/Navigation

Contracts/Models  -> Shared Kernel DTOs
Domain/           -> in-memory PSP/Service/PspService/Module/Feature graph
```

هیچ database seam یا Entity Framework dependency اضافه نشده است.

## جریان configuration

```text
/api/configs/{client}
  -> ConfigurationController
  -> IConfigProvider / ConfigProvider
  -> IPspConfigurationCatalog.Build(client)
  -> IFeatureCatalog factory برای هر فیچر
  -> IConfigurationResolver / ConfigurationResolver
  -> IPspMetadataProvider برای metadata دامنه
  -> ConfigCustomizationService
  -> همان DTO و route قبلی
```

`/api/navigations/{client}` و `/api/columns/{featureKey}` نیز routeهای قبلی را
حفظ کرده‌اند. `client` همان `Psp.Code` است و مقایسه clientها case-insensitive است.

## سه مفهوم جدا

1. **Feature Configuration** — `Contracts/Models/FeatureConfiguration.cs`
   تنظیمات اختصاصی فیچر: `FormConfig`، `ColumnConfigs` و `SearchBoxConfigs`.
2. **Feature Extension** — `Contracts/Models/FeatureExtension.cs`
   رابطه source/target و payload برای اعمال تنظیمات یک فیچر روی فیچر دیگر.
3. **Configuration Resolver** —
   `Application/Configuration/IConfigurationResolver.cs` و
   `Infrastructure/Configuration/ConfigurationResolver.cs`
   پیدا کردن مقصد، composition و ساخت گراف دامنه.

مدل دامنه در `Domain/` قرار دارد: `Psp`، `Service`، `PspService`، `Module` و `Feature`.
این مدل فقط در-memory است.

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

- tree-sitter-c-sharp: **238 فایل C#، بدون syntax error**.
- **169 تعریف، 298 ارجاع، 168 factory ارجاع‌شده، صفر ارجاع missing**.
- همه **172 ارجاع fully-qualified** به نوع/متد موجود در `Infrastructure/Modules`
  بررسی شده‌اند.
- **20 گروه PSP/module** با نسخه اولیه مقایسه شده‌اند؛ فقط دو حذف PEC موردخواست
  کاربر اعمال شده است.
- .NET SDK در محیط در دسترس نیست؛ بنابراین `dotnet build` و تست runtime انجام
  نشده است و سازگاری runtime API هنوز باید در CI یا محیط .NET تأیید شود.
