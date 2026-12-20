using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace EldenRingTrainer.Core.Services;

public sealed class OffsetTableService
{
    private readonly Dictionary<string, long> _offsets = new();

    public void LoadForVersion(string gameVersion)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "offsets", $"eldenring-{gameVersion}.json");
        if (!File.Exists(path)) return;
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        foreach (var prop in doc.RootElement.EnumerateObject())
            _offsets[prop.Name] = prop.Value.GetInt64();
    }

    public long Get(string key) => _offsets.TryGetValue(key, out var v) ? v : 0L;
    public bool Has(string key) => _offsets.ContainsKey(key);
    public int Count => _offsets.Count;
}