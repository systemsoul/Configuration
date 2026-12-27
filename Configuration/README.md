# Configuration framework

## جریان فعلی

```text
/api/configs/{client}
  -> ConfigProvider
  -> IClientConfigStrategy (wrapper سازگار با DI موجود)
  -> PspConfigurationCatalog.Build(client)
  -> FeatureCatalog factory برای هر فیچر
  -> ConfigurationResolver (Feature Extension + گراف دامنه)
  -> ConfigCustomizationService
  -> همان DTO و route قبلی
```

`/api/navigations/{client}` و `/api/columns/{featureKey}` نیز بدون تغییر route حفظ شده‌اند.
`client` همان `Psp.Code` است و مقایسه clientها case-insensitive است.

## سه مفهوم جدا

1. **Feature Configuration** — `Contracts/Models/FeatureConfiguration.cs`
   تنظیمات اختصاصی فیچر: `FormConfig`، `ColumnConfigs` و `SearchBoxConfigs`.
2. **Feature Extension** — `Contracts/Models/FeatureExtension.cs`
   رابطه source/target و payload برای اعمال تنظیمات یک فیچر روی فیچر دیگر.
3. **Configuration Resolver** — `Configuration/IConfigurationResolver.cs` و
   `Configuration/ConfigurationResolver.cs`
   پیدا کردن مقصد، composition و ساخت گراف دامنه.

مدل دامنه در `Domain/` قرار دارد: `Psp`، `Service`، `PspService`، `Module` و `Feature`.
این مدل فقط در-memory است و هیچ database seam یا entity framework dependency اضافه نشده است.

## کاتالوگ

- `FeatureCatalog`: همه **169 factory فعال** فیچرها را یک‌بار تعریف می‌کند.
- `PspConfigurationCatalog`: ترکیب **5 PSP** و **298 ارجاع فیچر** را تعریف می‌کند.
- `AssignCardsToMarket` در FeatureCatalog ثبت شده اما به PSP نسبت داده نشده است؛
  در configuration فعلی استفاده نشده و ارجاع navigation آن نیز commented است.
- `TestFeature` چون تمام فایل آن commented است، به‌عنوان factory فعال محسوب نمی‌شود.
- دو ارجاع ناموجود `CardIssuanceFeature.CreateCardIssuanceFeature` و
  `CardIssuanceFeature.CreateParentChildFeature` در PEC طبق تصمیم کاربر حذف شده‌اند.

استراتژی‌های قدیمی configuration به wrapperهای نازک تبدیل شده‌اند تا ثبت DI و
`IClientConfigStrategy` فعلی حفظ شود؛ لیست سخت‌کد فیچرها از آنها حذف شده است.
`FeatureComposer` و `FeatureAffect` فقط adapter سازگاری موقت هستند و مسیر جدید
از `FeatureExtension` و `ConfigurationResolver` استفاده می‌کند. resolver extensionها را
در گراف همان PSP ترکیب می‌کند. metadata داخلی `Affects` و `Extensions` در هر دو
serializer با `JsonIgnore` علامت‌گذاری شده‌اند تا به payload API اضافه نشوند.

## اعتبارسنجی

- همه فایل‌های C# با tree-sitter-c-sharp parse شده‌اند: 242 فایل، بدون ERROR node.
- همه ارجاع‌های FeatureCatalog و factoryهای fully-qualified بررسی شده‌اند.
- .NET SDK در محیط نصب نیست؛ بنابراین `dotnet build` و تست runtime انجام نشده است.
