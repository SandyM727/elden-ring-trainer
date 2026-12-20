using System.Collections.Generic;

namespace EldenRingTrainer.Core.Models;

public sealed class TrainerProfile
{
    public string GameVersion { get; set; } = "1.16.1";
    public bool GodMode { get; set; }
    public bool InfiniteStamina { get; set; }
    public bool InfiniteFPAndHP { get; set; }
    public bool StealthBypass { get; set; }
    public List<string> EnabledCheats { get; set; } = new();
    public Dictionary<string, string> Hotkeys { get; set; } = new();
}