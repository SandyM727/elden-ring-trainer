using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace EldenRingTrainer.Core.Adapters;

public sealed class MemoryReaderAdapter
{
    private IntPtr _handle;
    private IntPtr _baseAddress;

    public IntPtr BaseAddress => _baseAddress;

    public void Attach(Process process)
    {
        _handle = process.Handle;
        _baseAddress = process.MainModule?.BaseAddress ?? IntPtr.Zero;
    }

    public void Detach()
    {
        _handle = IntPtr.Zero;
        _baseAddress = IntPtr.Zero;
    }

    public bool CanRead(IntPtr addr) => _handle != IntPtr.Zero && addr != IntPtr.Zero;

    public int ReadInt32(IntPtr addr)
    {
        var buf = new byte[4];
        ReadProcessMemory(_handle, addr, buf, 4, out _);
        return BitConverter.ToInt32(buf, 0);
    }

    public float ReadFloat(IntPtr addr)
    {
        var buf = new byte[4];
        ReadProcessMemory(_handle, addr, buf, 4, out _);
        return BitConverter.ToSingle(buf, 0);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);
}