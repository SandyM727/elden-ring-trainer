using EldenRingTrainer.Core.Adapters;
using EldenRingTrainer.Core.Models;

namespace EldenRingTrainer.Core.Services;

public sealed class PlayerStatService
{
    private readonly MemoryReaderAdapter _reader;
    private readonly MemoryWriterAdapter _writer;
    private readonly OffsetTableService _offsets;

    public PlayerStatService(MemoryReaderAdapter reader, MemoryWriterAdapter writer, OffsetTableService offsets)
    {
        _reader = reader;
        _writer = writer;
        _offsets = offsets;
    }

    public PlayerStatsSnapshot ReadStats()
    {
        var baseAddr = _reader.BaseAddress + _offsets.Get("PlayerStatsStruct");
        return new PlayerStatsSnapshot
        {
            Level = _reader.ReadInt32(baseAddr + 0x08),
            Runes = _reader.ReadInt32(baseAddr + 0x0C),
            Vigor = _reader.ReadInt32(baseAddr + 0x10),
            Endurance = _reader.ReadInt32(baseAddr + 0x14),
            Strength = _reader.ReadInt32(baseAddr + 0x18),
            Dexterity = _reader.ReadInt32(baseAddr + 0x1C)
        };
    }

    public void SetRunes(int amount)
    {
        var addr = _reader.BaseAddress + _offsets.Get("PlayerStatsStruct") + 0x0C;
        _writer.WriteInt32(addr, amount);
    }

    public void SetLevel(int level)
    {
        var addr = _reader.BaseAddress + _offsets.Get("PlayerStatsStruct") + 0x08;
        _writer.WriteInt32(addr, level);
    }
}