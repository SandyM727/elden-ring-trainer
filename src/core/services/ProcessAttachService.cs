using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using EldenRingTrainer.Core.Adapters;

namespace EldenRingTrainer.Core.Services;

public sealed class ProcessAttachService
{
    private readonly MemoryReaderAdapter _reader;
    private Process? _target;

    public ProcessAttachService(MemoryReaderAdapter reader) => _reader = reader;

    public bool IsAttached => _target is { HasExited: false };

    public async Task<bool> AttachAsync()
    {
        var proc = Process.GetProcessesByName("eldenring").FirstOrDefault();
        if (proc is null) return false;
        _target = proc;
        _reader.Attach(proc);
        await Task.Delay(150);
        return _reader.CanRead(proc.MainModule?.BaseAddress ?? IntPtr.Zero);
    }

    public void Detach()
    {
        _reader.Detach();
        _target = null;
    }
}