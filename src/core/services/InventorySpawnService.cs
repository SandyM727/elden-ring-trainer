using EldenRingTrainer.Core.Adapters;
using EldenRingTrainer.Core.Models;

namespace EldenRingTrainer.Core.Services;

public sealed class InventorySpawnService
{
    private readonly MemoryWriterAdapter _writer;
    private readonly OffsetTableService _offsets;
    private static readonly int[] SpawnContainerOffsets = { 0x00, 0x08, 0x10, 0x18 };

    public InventorySpawnService(MemoryWriterAdapter writer, OffsetTableService offsets)
    {
        _writer = writer;
        _offsets = offsets;
    }

    public bool SpawnItem(ItemSpawnRequest request)
    {
        var container = _writer.BaseAddress + _offsets.Get("InventorySpawnBuffer");
        foreach (var off in SpawnContainerOffsets)
        {
            _writer.WriteInt32(container + off, 0);
        }
        _writer.WriteInt32(container + 0x00, request.ItemId);
        _writer.WriteInt32(container + 0x04, request.Quantity);
        _writer.WriteInt32(container + 0x08, request.UpgradeLevel);
        return true;
    }
}