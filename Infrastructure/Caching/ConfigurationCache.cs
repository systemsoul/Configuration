using System.Collections.Concurrent;
using Intek_BackofficeConfig.Application.Configuration;

namespace Intek_BackofficeConfig.Infrastructure.Caching;

public interface IConfigurationCache
{
    bool TryGet(string key, out FeatureConfigurationDto? value);
    void Set(string key, FeatureConfigurationDto value);
    void InvalidateFeature(string pspCode, string moduleCode, string featureCode);
    void InvalidatePsp(string pspCode);
}

// A small installation-local cache. If the cache becomes shared between PSPs,
// PspCode is already part of every key, so no cross-tenant entries can leak.
public sealed class ConfigurationCache : IConfigurationCache
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);
    private readonly ConcurrentDictionary<string, CacheEntry> _entries = new(StringComparer.OrdinalIgnoreCase);

    public bool TryGet(string key, out FeatureConfigurationDto? value)
    {
        value = null;
        if (!_entries.TryGetValue(key, out var entry))
            return false;
        if (entry.ExpiresAtUtc <= DateTime.UtcNow)
        {
            _entries.TryRemove(key, out _);
            return false;
        }
        value = entry.Value;
        return true;
    }

    public void Set(string key, FeatureConfigurationDto value)
    {
        _entries[key] = new CacheEntry(value, DateTime.UtcNow.Add(Lifetime));
    }

    public void InvalidateFeature(string pspCode, string moduleCode, string featureCode)
    {
        _entries.TryRemove(BuildKey(pspCode, moduleCode, featureCode), out _);
    }

    public void InvalidatePsp(string pspCode)
    {
        var prefix = $"psp:{pspCode}:";
        foreach (var key in _entries.Keys.Where(x => x.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            _entries.TryRemove(key, out _);
    }

    public static string BuildKey(string pspCode, string moduleCode, string featureCode)
        => $"psp:{pspCode}:module:{moduleCode}:feature-configuration:{featureCode}";

    private sealed record CacheEntry(FeatureConfigurationDto Value, DateTime ExpiresAtUtc);
}
