using System;
using System.Diagnostics;

namespace EldenRingTrainer.Core.Services;

public sealed class StealthBypassService
{
    private bool _initialized;
    private bool _bypassActive;

    public void Initialize()
    {
        _initialized = true;
    }

    public bool IsInitialized => _initialized;
    public bool IsBypassActive => _bypassActive;

    public bool EnableBypass()
    {
        if (!_initialized) return false;
        _bypassActive = true;
        return true;
    }

    public void DisableBypass() => _bypassActive = false;

    public bool IsAntiCheatPresent()
    {
        var procs = Process.GetProcesses();
        foreach (var p in procs)
            if (p.ProcessName.Contains("EAC", StringComparison.OrdinalIgnoreCase) ||
                p.ProcessName.Contains("EasyAntiCheat", StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }
}