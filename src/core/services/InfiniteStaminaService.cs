using EldenRingTrainer.Core.Adapters;

namespace EldenRingTrainer.Core.Services;

public sealed class InfiniteStaminaService
{
    private readonly MemoryWriterAdapter _writer;
    private readonly OffsetTableService _offsets;
    private bool _active;

    public InfiniteStaminaService(MemoryWriterAdapter writer, OffsetTableService offsets)
    {
        _writer = writer;
        _offsets = offsets;
    }

    public bool IsActive => _active;

    public void Enable() { _writer.WriteFloat(_writer.BaseAddress + _offsets.Get("PlayerStamina"), 1000f); _active = true; }
    public void Disable() => _active = false;
}