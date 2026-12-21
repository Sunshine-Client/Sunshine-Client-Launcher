using System.Runtime.InteropServices;

namespace Sunshine_Client_Launcher;

internal static class NativeBackend
{
    private const string DllName = "SunshineNative.dll";

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void StartDiscordPresence(ulong appId);

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void TickDiscordPresence();

    [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void StopDiscordPresence();
}
