using System.Text.Json.Serialization;

namespace Intek_BackofficeConfig.Contracts.Models.Form;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FormField), typeDiscriminator: "simple")]
[JsonDerivedType(typeof(FormGroupConfig), typeDiscriminator: "group")]
public abstract class FormElement
{
    public string Key { get; init; } = default!; // نام فیلد یا گروه در انگولار

    public bool ReadOnly { get; init; } = false;

    public object? DefaultValue { get; init; } // مقدار پیش‌فرض

    [Newtonsoft.Json.JsonConverter(typeof(ValidatorListConverter))]
    public List<Validator>? Validators { get; init; } // ولیدیتورها
}

public sealed class FormField : FormElement;

public class FormGroupConfig : FormElement
{
    public List<FormElement> Children { get; init; } = new List<FormElement>();

    public FormGroupConfig(string key, List<FormElement> children, object? defaultValue = null, List<Validator>? validators = null)
    {
        Key = key;
        Children = children;
        DefaultValue = defaultValue;
        Validators = validators;
    }
}