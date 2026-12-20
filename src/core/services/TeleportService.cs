using EldenRingTrainer.Core.Adapters;
using EldenRingTrainer.Core.Models;

namespace EldenRingTrainer.Core.Services;

public sealed class TeleportService
{
    private readonly MemoryWriterAdapter _writer;
    private readonly OffsetTableService _offsets;

    public TeleportService(MemoryWriterAdapter writer, OffsetTableService offsets)
    {
        _writer = writer;
        _offsets = offsets;
    }

    public void TeleportTo(Vector3 position)
    {
        var addr = _writer.BaseAddress + _offsets.Get("PlayerPosition");
        _writer.WriteFloat(addr + 0x00, position.X);
        _writer.WriteFloat(addr + 0x04, position.Y);
        _writer.WriteFloat(addr + 0x08, position.Z);
    }

    public Vector3 GetCurrentPosition()
    {
        var addr = _writer.BaseAddress + _offsets.Get("PlayerPosition");
        return new Vector3(
            _writer.ReadFloat(addr + 0x00),
            _writer.ReadFloat(addr + 0x04),
            _writer.ReadFloat(addr + 0x08));
    }
}