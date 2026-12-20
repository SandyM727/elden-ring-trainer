using System;
using System.Runtime.InteropServices;

namespace EldenRingTrainer.Core.Adapters;

public sealed class MemoryWriterAdapter
{
    private IntPtr _handle;
    private IntPtr _baseAddress;

    public IntPtr BaseAddress => _baseAddress;

    public void Attach(IntPtr handle, IntPtr baseAddress)
    {
        _handle = handle;
        _baseAddress = baseAddress;
    }

    public void WriteInt32(IntPtr addr, int value)
    {
        var buf = BitConverter.GetBytes(value);
        WriteProcessMemory(_handle, addr, buf, 4, out _);
    }

    public void WriteFloat(IntPtr addr, float value)
    {
        var buf = BitConverter.GetBytes(value);
        WriteProcessMemory(_handle, addr, buf, 4, out _);
    }

    public float ReadFloat(IntPtr addr)
    {
        var buf = new byte[4];
        ReadProcessMemory(_handle, addr, buf, 4, out _);
        return BitConverter.ToSingle(buf, 0);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);
}