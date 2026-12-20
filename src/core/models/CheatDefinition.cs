namespace EldenRingTrainer.Core.Models;

public sealed class CheatDefinition
{
    public string Name { get; set; } = string.Empty;
    public string Hotkey { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public bool Enabled { get; set; }
    public string OffsetKey { get; set; } = string.Empty;
}