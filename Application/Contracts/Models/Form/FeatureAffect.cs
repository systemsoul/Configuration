namespace Intek_BackofficeConfig.Contracts.Models.Form;

public sealed class FeatureAffect
{
    public string TargetFeature { get; init; } = default!;  // نام فیچر مقصد
    public AffectType Type { get; init; }                   // نوع تأثیر: AddField, AddAction
    public IList<object>? Payload { get; init; }            // داده‌ی مربوطه (مثلاً فیلدهای جدید)
}

public enum AffectType
{
    AddField,
    AddContextAction,
    ModifyValidator
}