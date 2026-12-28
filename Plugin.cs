using System;
using System.Threading;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace RaidMute;

[BepInPlugin("com.tsyo.raidmute", "tsyo-RaidMute", "1.0.0")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;
    static volatile bool muting;
    static readonly object Gate = new();
    static readonly BrowserAudio Audio = new();

    public override void Load()
    {
        Logger = Log;
        var harmony = new Harmony("com.tsyo.raidmute");
        Hook(harmony, typeof(EFT.GameWorld), "OnGameStarted", nameof(Spawned)); // 出撃
        Hook(harmony, typeof(EFT.Player), "OnDead", nameof(Dead));              // 死亡
        Hook(harmony, typeof(EFT.GameWorld), "Dispose", nameof(Ended));          // 脱出・離脱
        AddComponent<QuitWatcher>();
    }

    void Hook(Harmony harmony, Type type, string name, string handler)
    {
        try
        {
            harmony.Patch(AccessTools.DeclaredMethod(type, name), postfix: new HarmonyMethod(typeof(Plugin), handler));
            Log.LogInfo($"hook: {type.Name}.{name}");
        }
        catch (Exception e) { Log.LogError($"{type.Name}.{name}: {e.Message}"); }
    }

    static void Spawned(EFT.GameWorld __instance)
    {
        if (__instance.GetIl2CppType().Name.Contains("Hideout")) return; // 隠れ家は除外
        Set(true, "spawn");
    }

    static void Dead(EFT.Player __instance)
    {
        if (__instance.IsYourPlayer) Set(false, "dead");
    }

    static void Ended()
    {
        if (muting) Set(false, "raid end");
    }

    static void Set(bool value, string reason)
    {
        muting = value;
        Logger.LogInfo(reason);
        ThreadPool.QueueUserWorkItem(_ => Apply());
    }

    static void Apply()
    {
        lock (Gate)
        {
            try
            {
                if (muting) Audio.Mute();
                else Audio.Restore();
            }
            catch (Exception e) { Logger.LogError(e); }
        }
    }

    internal static void Quit()
    {
        muting = false;
        Apply();
    }
}

public class QuitWatcher : MonoBehaviour
{
    public QuitWatcher(IntPtr ptr) : base(ptr) { }
    void OnApplicationQuit() => Plugin.Quit();
}
