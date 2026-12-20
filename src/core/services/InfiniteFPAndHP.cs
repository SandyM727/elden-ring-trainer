using EldenRingTrainer.Core.Adapters;

namespace EldenRingTrainer.Core.Services;

public sealed class InfiniteFPAndHP
{
    private readonly MemoryWriterAdapter _writer;
    private readonly OffsetTableService _offsets;
    private bool _active;

    public InfiniteFPAndHP(MemoryWriterAdapter writer, OffsetTableService offsets)
    {
        _writer = writer;
        _offsets = offsets;
    }

    public bool IsActive => _active;

    public void Enable()
    {
        _writer.WriteFloat(_writer.BaseAddress + _offsets.Get("PlayerFP"), 9999f);
        _writer.WriteFloat(_writer.BaseAddress + _offsets.Get("PlayerHP"), 9999f);
        _active = true;
    }

    public void Disable() => _active = false;
}