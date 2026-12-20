namespace EldenRingTrainer.Core.Models;

public sealed class ItemSpawnRequest
{
    public int ItemId { get; set; }
    public int Quantity { get; set; } = 1;
    public int UpgradeLevel { get; set; } = 0;
    public string? DisplayName { get; set; }
}