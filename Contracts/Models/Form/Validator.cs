using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intek_BackofficeConfig.Contracts.Models.Form;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RequiredValidator), "required")]
[JsonDerivedType(typeof(MinLengthValidator), "minLength")]
[JsonDerivedType(typeof(MaxLengthValidator), "maxLength")]
[JsonDerivedType(typeof(MinValidator), "min")]
[JsonDerivedType(typeof(MaxValidator), "max")]
[JsonDerivedType(typeof(PatternValidator), "pattern")]
[JsonDerivedType(typeof(EmailValidator), "email")]
[JsonDerivedType(typeof(PostalCodeValidator), "postalCode")]
[JsonDerivedType(typeof(MobileValidator), "mobile")]
[JsonDerivedType(typeof(MatchFieldValidator), "match")]
[JsonDerivedType(typeof(CompareFieldValidator), "compare")]
[JsonDerivedType(typeof(ExactLengthValidator), "exactLength")]
[JsonDerivedType(typeof(AllowedLengthsValidator), "allowedLengths")]
public abstract class Validator
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorMessage { get; set; } // پیام خطای اختصاصی
    public abstract ValidatorFn ToValidatorFn();
}
public class AllowedLengthsValidator : Validator
{
    public List<int> Values { get; set; } = new();

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "allowedLengths",
        Parameters = new Dictionary<string, object>
        {
            ["values"] = Values,
            ["message"] = ErrorMessage ?? "طول مقدار وارد شده معتبر نیست"
        }
    };
}
public class CompareFieldValidator : Validator
{
    public string Field { get; set; } = string.Empty;

    public string Operator { get; set; } = string.Empty;

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "compare",
        Parameters = new Dictionary<string, object>
        {
            ["field"] = Field,
            ["operator"] = Operator,
            ["message"] = ErrorMessage ?? "مقدار وارد شده معتبر نیست"
        }
    };
}
public class RequiredValidator : Validator
{
    public override ValidatorFn ToValidatorFn() => new ValidatorFn { Name = "required" };
}
public class MobileValidator : Validator
{
    public override ValidatorFn ToValidatorFn() => new ValidatorFn { Name = "mobile" };
}
public class MatchFieldValidator : Validator
{
    [JsonPropertyName("value")]
    public string Field { get; set; } = string.Empty; // اسم فیلدی که باید باهاش مقایسه بشه

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "match",
        Parameters = new Dictionary<string, object>
        {
            ["value"] = Field,
            ["message"] = ErrorMessage ?? "مقدار وارد شده با فیلد مربوطه یکسان نیست"
        }
    };
}

public class MinLengthValidator : Validator
{
    public int Value { get; set; }

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "minLength",
        Parameters = new Dictionary<string, object> { ["value"] = Value }
    };
}

public class MaxLengthValidator : Validator
{
    public int Value { get; set; }

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "maxLength",
        Parameters = new Dictionary<string, object> { ["value"] = Value }
    };
}

public class MinValidator : Validator
{
    public int Value { get; set; }

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "min",
        Parameters = new Dictionary<string, object> { ["value"] = Value }
    };
}

public class MaxValidator : Validator
{
    public int Value { get; set; }

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "max",
        Parameters = new Dictionary<string, object> { ["value"] = Value }
    };
}

public class PatternValidator : Validator
{
    public string Value { get; set; } = string.Empty;

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "pattern",
        Parameters = new Dictionary<string, object>
        {
            ["value"] = Value,
            ["message"] = ErrorMessage ?? "فرمت وارد شده معتبر نیست" // پیام پیش‌فرض
        }
    };
}

public class EmailValidator : Validator
{
    public override ValidatorFn ToValidatorFn() => new ValidatorFn { Name = "email" };
}

public class PostalCodeValidator : Validator
{
    public override ValidatorFn ToValidatorFn() => new ValidatorFn { Name = "postalCode" };
}
public class ExactLengthValidator : Validator
{
    public int Value { get; set; }

    public override ValidatorFn ToValidatorFn() => new ValidatorFn
    {
        Name = "exactLength",
        Parameters = new Dictionary<string, object>
        {
            ["value"] = Value,
            ["message"] = ErrorMessage ?? $"طول مقدار باید دقیقاً {Value} رقم باشد"
        }
    };
}

// مدل ساده برای خروجی نهایی به انگولار
public class ValidatorFn
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object>? Parameters { get; set; }
}

// Custom Converter برای تبدیل Dictionary قدیمی به Validator جدید

public class ValidatorListConverter : JsonConverter<List<Validator>>
{
    public override List<Validator>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var validators = new List<Validator>();

        if (reader.TokenType == JsonTokenType.StartArray)
        {
            // فرمت جدید: آرایه‌ای از آبجکت‌ها
            return JsonSerializer.Deserialize<List<Validator>>(ref reader, options);
        }
        else if (reader.TokenType == JsonTokenType.StartObject)
        {
            // فرمت قدیمی: دیکشنری - برای Backward Compatibility
            var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(ref reader, options);
            if (dict != null)
            {
                foreach (var kvp in dict)
                {
                    var validator = CreateValidatorFromOldFormat(kvp.Key, kvp.Value);
                    if (validator != null)
                        validators.Add(validator);
                }
            }
        }

        return validators.Count > 0 ? validators : null;
    }

    private Validator? CreateValidatorFromOldFormat(string type, object? value)
    {
        return type switch
        {
            "required" => new RequiredValidator(),
            "email" => new EmailValidator(),
            "postalCode" => new PostalCodeValidator(),
            "minLength" when value is JsonElement elem && elem.ValueKind == JsonValueKind.Number =>
                new MinLengthValidator { Value = elem.GetInt32() },
            "maxLength" when value is JsonElement elem && elem.ValueKind == JsonValueKind.Number =>
                new MaxLengthValidator { Value = elem.GetInt32() },
            "min" when value is JsonElement elem && elem.ValueKind == JsonValueKind.Number =>
                new MinValidator { Value = elem.GetInt32() },
            "max" when value is JsonElement elem && elem.ValueKind == JsonValueKind.Number =>
                new MaxValidator { Value = elem.GetInt32() },
            "pattern" when value is JsonElement elem && elem.ValueKind == JsonValueKind.String =>
                new PatternValidator { Value = elem.GetString() ?? string.Empty },
            _ => null
        };
    }

    public override void Write(Utf8JsonWriter writer, List<Validator> value, JsonSerializerOptions options)
    {
        System.Text.Json.JsonSerializer.Serialize(writer, value, options);
    }
}