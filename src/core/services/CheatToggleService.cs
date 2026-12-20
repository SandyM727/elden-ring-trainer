using System;
using System.Collections.Generic;
using EldenRingTrainer.Core.Models;

namespace EldenRingTrainer.Core.Services;

public sealed class CheatToggleService
{
    private readonly Dictionary<string, CheatDefinition> _definitions = new();
    public event EventHandler<CheatStateChangedEventArgs>? CheatStateChanged;

    public void Register(CheatDefinition definition) => _definitions[definition.Name] = definition;

    public void Set(string name, bool enabled)
    {
        if (!_definitions.TryGetValue(name, out var def)) return;
        def.Enabled = enabled;
        CheatStateChanged?.Invoke(this, new CheatStateChangedEventArgs(name, enabled));
    }

    public void LoadFromMemory()
    {
        foreach (var def in _definitions.Values)
            if (def.Enabled) CheatStateChanged?.Invoke(this, new CheatStateChangedEventArgs(def.Name, true));
    }

    public IReadOnlyCollection<CheatDefinition> All => _definitions.Values;
}

public sealed record CheatStateChangedEventArgs(string CheatName, bool Enabled);