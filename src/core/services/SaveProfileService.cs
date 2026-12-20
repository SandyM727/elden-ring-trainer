using System.IO;
using System.Text.Json;
using EldenRingTrainer.Core.Models;

namespace EldenRingTrainer.Core.Services;

public sealed class SaveProfileService
{
    private readonly string _profilePath = Path.Combine(
        System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
        "EldenRingTrainer", "trainer-profile.local.json");

    public void EnsureProfileFile()
    {
        var dir = Path.GetDirectoryName(_profilePath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        if (!File.Exists(_profilePath))
            File.WriteAllText(_profilePath, JsonSerializer.Serialize(new TrainerProfile()));
    }

    public TrainerProfile Load()
    {
        if (!File.Exists(_profilePath)) return new TrainerProfile();
        return JsonSerializer.Deserialize<TrainerProfile>(File.ReadAllText(_profilePath)) ?? new TrainerProfile();
    }

    public void Save(TrainerProfile profile)
    {
        File.WriteAllText(_profilePath, JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true }));
    }
}