using EldenRingTrainer.Core.Adapters;

namespace EldenRingTrainer.Core.Services;

public sealed class GodModeService
{
    private readonly MemoryWriterAdapter _writer;
    private readonly OffsetTableService _offsets;
    private bool _active;

    public GodModeService(MemoryWriterAdapter writer, OffsetTableService offsets)
    {
        _writer = writer;
        _offsets = offsets;
    }

    public bool IsActive => _active;

    public void Enable()
    {
        var hpAddr = _writer.BaseAddress + _offsets.Get("PlayerHP") + 0x00;
        _writer.WriteFloat(hpAddr, 9999f);
        _writer.WriteFloat(hpAddr + 0x04, 9999f);
        _active = true;
    }

    public void Disable() => _active = false;
}