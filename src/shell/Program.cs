using System;
using System.Windows;
using EldenRingTrainer.Core.Services;
using EldenRingTrainer.Shell;

namespace EldenRingTrainer.Shell;

public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            var bootstrap = new TrainerBootstrap();
            bootstrap.Initialize(args);
            var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
            app.Run(new TrainerWindow(bootstrap));
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Trainer failed to start:\n{ex.Message}", "Elden Ring Trainer",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return 1;
        }
    }
}