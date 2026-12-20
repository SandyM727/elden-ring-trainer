using System.Windows;
using EldenRingTrainer.Core.Services;

namespace EldenRingTrainer.Shell;

public partial class TrainerWindow : Window
{
    private readonly TrainerBootstrap _bootstrap;
    private readonly CheatToggleService _toggles;

    public TrainerWindow(TrainerBootstrap bootstrap)
    {
        InitializeComponent();
        _bootstrap = bootstrap;
        _toggles = bootstrap.Resolve<CheatToggleService>();
        _toggles.CheatStateChanged += OnCheatStateChanged;
    }

    private async void OnAttachClick(object sender, RoutedEventArgs e)
    {
        AttachStatusText.Text = "Attaching...";
        var ok = await _bootstrap.Resolve<ProcessAttachService>().AttachAsync();
        AttachStatusText.Text = ok ? "Attached to eldenring.exe" : "eld enring.exe not found";
        if (ok) _toggles.LoadFromMemory();
    }

    private void OnCheatStateChanged(object? sender, CheatStateChangedEventArgs e)
    {
        Dispatcher.Invoke(() => AttachStatusText.Text = $"{e.CheatName}: {(e.Enabled ? "ON" : "OFF")}");
    }
}