using System;
using System.Runtime.InteropServices;

namespace EldenRingTrainer.Native;

public static class NativeOffsets
{
    public const long PlayerHP = 0x0F5A2B40;
    public const long PlayerFP = 0x0F5A2B44;
    public const long PlayerStamina = 0x0F5A2B48;
    public const long PlayerPosition = 0x0F5A2C00;
    public const long PlayerStatsStruct = 0x0F5A3000;
    public const long InventorySpawnBuffer = 0x0F5A4000;

    public static string Describe(long offset) => $"0x{offset:X8}";

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern short GetAsyncKeyState(int vKey);
}