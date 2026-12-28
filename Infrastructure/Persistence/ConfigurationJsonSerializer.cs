using System.Text.Json;
using System.Text.Json.Serialization;
using Configuration.Contracts.Models;
using Configuration.Contracts.Models.Form;
using Configuration.Contracts.Models.Navigations;
using Configuration.Contracts.Models.Searchbox;
using Configuration.Contracts.Models.Table;

namespace Configuration.Infrastructure.Persistence;

/// <summary>
/// Serializes the persistence representation of API configuration objects.
/// Extension payloads need explicit type information because the API contract
/// intentionally exposes them as <see cref="object"/> instances.
/// </summary>
public static class ConfigurationJsonSerializer
{
    private static readonly JsonSerializerOptions Options = CreateOptions();

    public static string SerializeFeature(Feature feature)
    {
        ArgumentNullException.ThrowIfNull(feature);
        return JsonSerializer.Serialize(ToState(feature), Options);
    }

    public static JsonElement SerializeFeatureToElement(Feature feature)
    {
        ArgumentNullException.ThrowIfNull(feature);
        return JsonSerializer.SerializeToElement(ToState(feature), Options);
    }

    public static Feature DeserializeFeature(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var state = JsonSerializer.Deserialize<FeatureState>(json, Options)
            ?? throw new JsonException("The feature configuration is empty.");
        return FromState(state);
    }

    public static Feature DeserializeFeature(JsonElement element)
    {
        var state = element.Deserialize<FeatureState>(Options)
            ?? throw new JsonException("The feature configuration is empty.");
        return FromState(state);
    }

    public static string SerializeNavigation(Navigation navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        return JsonSerializer.Serialize(navigation, Options);
    }

    public static JsonElement SerializeNavigationToElement(Navigation navigation)
    {
        ArgumentNullException.ThrowIfNull(navigation);
        return JsonSerializer.SerializeToElement(navigation, Options);
    }

    public static Navigation DeserializeNavigation(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        return JsonSerializer.Deserialize<Navigation>(json, Options)
            ?? throw new JsonException("The navigation configuration is empty.");
    }

    public static Navigation DeserializeNavigation(JsonElement element)
    {
        return element.Deserialize<Navigation>(Options)
            ?? throw new JsonException("The navigation configuration is empty.");
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };
        options.Converters.Add(new PrimitiveObjectJsonConverter());
        options.Converters.Add(new FeatureExtensionJsonConverter());
        options.Converters.Add(new FeatureAffectJsonConverter());
        return options;
    }

    private static FeatureState ToState(Feature feature) => new()
    {
        FeatureName = feature.FeatureName,
        Enabled = feature.Enabled,
        SearchBoxConfigs = feature.SearchBoxConfigs,
        FormConfig = feature.FormConfig,
        ColumnConfigs = feature.ColumnConfigs,
        ContextMenuActions = feature.ContextMenuActions,
        Extensions = feature.Extensions,
        Affects = feature.Affects,
    };

    private static Feature FromState(FeatureState state) => new()
    {
        FeatureName = state.FeatureName!,
        Enabled = state.Enabled,
        SearchBoxConfigs = state.SearchBoxConfigs,
        FormConfig = state.FormConfig,
        ColumnConfigs = state.ColumnConfigs,
        ContextMenuActions = state.ContextMenuActions,
        Extensions = state.Extensions,
        Affects = state.Affects,
    };

    private static object? ReadPayload(JsonElement element, int payloadKind, JsonSerializerOptions options)
    {
        if (element.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        // AddField and ModifyValidator carry FormElement instances. AddContextAction
        // carries ContextMenuAction instances. Other values are retained as JSON.
        if (payloadKind == (int)FeatureExtensionType.AddField ||
            payloadKind == (int)FeatureExtensionType.ModifyValidator)
        {
            return element.Deserialize<FormElement>(options)
                ?? throw new JsonException("A form extension payload item is null.");
        }

        if (payloadKind == (int)FeatureExtensionType.AddContextAction)
        {
            return element.Deserialize<ContextMenuAction>(options)
                ?? throw new JsonException("A context-menu extension payload item is null.");
        }

        return element.Deserialize<object>(options);
    }

    private static void WritePayload(
        Utf8JsonWriter writer,
        IEnumerable<object>? payload,
        int payloadKind,
        JsonSerializerOptions options)
    {
        if (payload is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStartArray();
        foreach (var item in payload)
        {
            if (item is null)
            {
                writer.WriteNullValue();
                continue;
            }

            if (item is FormElement form &&
                (payloadKind == (int)FeatureExtensionType.AddField ||
                 payloadKind == (int)FeatureExtensionType.ModifyValidator))
            {
                // Serialize through the base contract so the $type discriminator
                // is emitted for both simple fields and nested groups.
                JsonSerializer.Serialize(writer, form, typeof(FormElement), options);
            }
            else
            {
                JsonSerializer.Serialize(writer, item, item.GetType(), options);
            }
        }
        writer.WriteEndArray();
    }

    private static JsonElement? GetProperty(JsonElement element, string name)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return property.Value;
            }
        }
        return null;
    }

    private static string? ReadString(JsonElement? property) =>
        property is { ValueKind: JsonValueKind.String } value ? value.GetString() : null;

    private static TEnum ReadEnum<TEnum>(JsonElement? property) where TEnum : struct
    {
        if (property is not { } value)
        {
            throw new JsonException($"Missing {typeof(TEnum).Name} value.");
        }

        if (value.ValueKind == JsonValueKind.Number)
        {
            return (TEnum)Enum.ToObject(typeof(TEnum), value.GetInt32());
        }

        if (value.ValueKind == JsonValueKind.String &&
            Enum.TryParse<TEnum>(value.GetString(), ignoreCase: true, out var parsed))
        {
            return parsed;
        }

        throw new JsonException($"Invalid {typeof(TEnum).Name} value.");
    }

    private static List<object>? ReadPayloadArray(
        JsonElement? property,
        int payloadKind,
        JsonSerializerOptions options)
    {
        if (property is null || property.Value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (property.Value.ValueKind != JsonValueKind.Array)
        {
            throw new JsonException("The extension payload must be an array.");
        }

        var result = new List<object>();
        foreach (var item in property.Value.EnumerateArray())
        {
            result.Add(ReadPayload(item, payloadKind, options)!);
        }
        return result;
    }

    /// <summary>
    /// System.Text.Json otherwise materializes every object-valued property as
    /// JsonElement. Configuration defaults and button values are primitive in the
    /// existing factories, so retain their CLR primitive types on a DB round trip.
    /// </summary>
    private sealed class PrimitiveObjectJsonConverter : JsonConverter<object>
    {
        public override object? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            return ToClrValue(document.RootElement);
        }

        public override void Write(
            Utf8JsonWriter writer,
            object value,
            JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            if (value is JsonElement element)
            {
                element.WriteTo(writer);
                return;
            }

            if (value.GetType() == typeof(object))
            {
                writer.WriteStartObject();
                writer.WriteEndObject();
                return;
            }

            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }

        private static object? ToClrValue(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    return null;
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                case JsonValueKind.String:
                    return element.GetString();
                case JsonValueKind.Number:
                    if (element.TryGetInt32(out var intValue))
                    {
                        return intValue;
                    }
                    if (element.TryGetInt64(out var longValue))
                    {
                        return longValue;
                    }
                    if (element.TryGetDecimal(out var decimalValue))
                    {
                        return decimalValue;
                    }
                    return element.GetDouble();
                default:
                    // Complex object values have no CLR type discriminator in the
                    // API contract. Keep them as a standalone JSON element.
                    return element.Clone();
            }
        }
    }

    private sealed class FeatureState
    {
        public string? FeatureName { get; set; }
        public bool Enabled { get; set; }
        public List<SearchBoxConfig>? SearchBoxConfigs { get; set; }
        public FormConfig? FormConfig { get; set; }
        public IList<ColumnConfig>? ColumnConfigs { get; set; }
        public List<ContextMenuAction>? ContextMenuActions { get; set; }
        public List<FeatureExtension>? Extensions { get; set; }
        public List<FeatureAffect>? Affects { get; set; }
    }

    private sealed class FeatureExtensionJsonConverter : JsonConverter<FeatureExtension>
    {
        public override FeatureExtension Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            var type = ReadEnum<FeatureExtensionType>(GetProperty(root, "Type"));
            return new FeatureExtension
            {
                SourceFeatureKey = ReadString(GetProperty(root, "SourceFeatureKey")) ?? string.Empty,
                TargetFeatureKey = ReadString(GetProperty(root, "TargetFeatureKey"))!,
                Type = type,
                Payload = ReadPayloadArray(GetProperty(root, "Payload"), (int)type, options),
            };
        }

        public override void Write(
            Utf8JsonWriter writer,
            FeatureExtension value,
            JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("SourceFeatureKey", value.SourceFeatureKey);
            writer.WriteString("TargetFeatureKey", value.TargetFeatureKey);
            writer.WriteNumber("Type", (int)value.Type);
            writer.WritePropertyName("Payload");
            WritePayload(writer, value.Payload, (int)value.Type, options);
            writer.WriteEndObject();
        }
    }

    private sealed class FeatureAffectJsonConverter : JsonConverter<FeatureAffect>
    {
        public override FeatureAffect Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            var type = ReadEnum<AffectType>(GetProperty(root, "Type"));
            return new FeatureAffect
            {
                TargetFeature = ReadString(GetProperty(root, "TargetFeature"))!,
                Type = type,
                Payload = ReadPayloadArray(GetProperty(root, "Payload"), (int)type, options),
            };
        }

        public override void Write(
            Utf8JsonWriter writer,
            FeatureAffect value,
            JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("TargetFeature", value.TargetFeature);
            writer.WriteNumber("Type", (int)value.Type);
            writer.WritePropertyName("Payload");
            WritePayload(writer, value.Payload, (int)value.Type, options);
            writer.WriteEndObject();
        }
    }
}
