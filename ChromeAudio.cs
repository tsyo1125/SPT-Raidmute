using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace RaidMute;

// Windows の音量ミキサー上でブラウザだけをミュートする
class BrowserAudio
{
    static readonly HashSet<string> Names = new(StringComparer.OrdinalIgnoreCase)
        { "chrome", "msedge", "firefox", "brave", "opera" };

    readonly HashSet<string> mutedByUs = new();

    public void Mute() => ForEachBrowser((id, vol) =>
    {
        if (mutedByUs.Contains(id)) return;
        Check(vol.GetMute(out bool muted));
        if (muted) return; // 元からミュートなら触らない
        var ctx = Guid.Empty;
        Check(vol.SetMute(true, ref ctx));
        mutedByUs.Add(id);
        Plugin.Logger.LogInfo("Browser muted");
    });

    public void Restore()
    {
        if (mutedByUs.Count == 0) return;
        var restored = new HashSet<string>();
        ForEachBrowser((id, vol) =>
        {
            if (!mutedByUs.Contains(id)) return;
            var ctx = Guid.Empty;
            Check(vol.SetMute(false, ref ctx));
            restored.Add(id);
        });
        // 解除できたものだけ忘れる。失敗・未発見のものは次回（レイド終了・ゲーム終了）に再試行する
        mutedByUs.ExceptWith(restored);
        Plugin.Logger.LogInfo("Browsers restored");
    }

    void ForEachBrowser(Action<string, ISimpleAudioVolume> action)
    {
        var enumerator = (IMMDeviceEnumerator)new MMDeviceEnumerator();
        Check(enumerator.EnumAudioEndpoints(0 /* 出力 */, 1 /* 有効 */, out var devices));
        Check(devices.GetCount(out uint deviceCount));
        for (uint d = 0; d < deviceCount; d++)
        {
            // 1台のデバイスや1つのセッションで失敗しても、残りは処理する
            try
            {
                Check(devices.Item(d, out var device));
                var iid = typeof(IAudioSessionManager2).GUID;
                Check(device.Activate(ref iid, 23, IntPtr.Zero, out var obj));
                Check(((IAudioSessionManager2)obj).GetSessionEnumerator(out var sessions));
                Check(sessions.GetCount(out int count));
                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        Check(sessions.GetSession(i, out var session));
                        var control = (IAudioSessionControl2)session;
                        if (control.GetProcessId(out uint pid) < 0 || !IsBrowser(pid)) continue;
                        Check(control.GetSessionInstanceIdentifier(out string id));
                        action(id, (ISimpleAudioVolume)session);
                    }
                    catch (Exception e) { Plugin.Logger.LogError(e); }
                }
            }
            catch (Exception e) { Plugin.Logger.LogError(e); }
        }
    }

    bool IsBrowser(uint pid)
    {
        try
        {
            using var process = Process.GetProcessById((int)pid);
            return Names.Contains(process.ProcessName);
        }
        catch { return false; }
    }

    static void Check(int hr) { if (hr < 0) Marshal.ThrowExceptionForHR(hr); }
}

[ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
class MMDeviceEnumerator { }

[ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceEnumerator
{
    [PreserveSig] int EnumAudioEndpoints(int flow, int state, out IMMDeviceCollection devices);
}

[ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDeviceCollection
{
    [PreserveSig] int GetCount(out uint count);
    [PreserveSig] int Item(uint index, out IMMDevice device);
}

[ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IMMDevice
{
    [PreserveSig] int Activate(ref Guid iid, int context, IntPtr parameters, [MarshalAs(UnmanagedType.IUnknown)] out object result);
}

[ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioSessionManager2
{
    void Unused1(); void Unused2();
    [PreserveSig] int GetSessionEnumerator(out IAudioSessionEnumerator sessions);
}

[ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioSessionEnumerator
{
    [PreserveSig] int GetCount(out int count);
    [PreserveSig] int GetSession(int index, [MarshalAs(UnmanagedType.IUnknown)] out object session);
}

[ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IAudioSessionControl2
{
    void U1(); void U2(); void U3(); void U4(); void U5(); void U6(); void U7(); void U8(); void U9(); void U10();
    [PreserveSig] int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)] out string id);
    [PreserveSig] int GetProcessId(out uint pid);
}

[ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface ISimpleAudioVolume
{
    void U1(); void U2();
    [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, ref Guid context);
    [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
}
