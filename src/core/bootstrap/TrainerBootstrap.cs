using System;
using System.Collections.Generic;
using EldenRingTrainer.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EldenRingTrainer.Core.Services;

public sealed class TrainerBootstrap
{
    private readonly IServiceProvider _provider;

    public TrainerBootstrap()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ProcessAttachService>();
        services.AddSingleton<MemoryReaderAdapter>();
        services.AddSingleton<MemoryWriterAdapter>();
        services.AddSingleton<CheatToggleService>();
        services.AddSingleton<OffsetTableService>();
        services.AddSingleton<PlayerStatService>();
        services.AddSingleton<InventorySpawnService>();
        services.AddSingleton<GodModeService>();
        services.AddSingleton<InfiniteStaminaService>();
        services.AddSingleton<InfiniteFPAndHP>();
        services.AddSingleton<StealthBypassService>();
        services.AddSingleton<TeleportService>();
        services.AddSingleton<SaveProfileService>();
        _provider = services.BuildServiceProvider();
    }

    public void Initialize(string[] args)
    {
        Resolve<OffsetTableService>().LoadForVersion("1.16.1");
        Resolve<StealthBypassService>().Initialize();
        Resolve<SaveProfileService>().EnsureProfileFile();
    }

    public T Resolve<T>() where T : notnull => _provider.GetRequiredService<T>();
}