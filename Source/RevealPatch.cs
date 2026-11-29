using Barotrauma;
using HarmonyLib;

namespace RevealOnArrival;

[HarmonyPatch(typeof(GameScreen), nameof(GameScreen.DrawMap))]
public static class RevealPatch
{
    private static LosMode? _savedMode;

    private static bool IsInStation()
    {
        Submarine sub = Character.Controlled?.Submarine;
        return Level.Loaded?.Type == LevelData.LevelType.Outpost
               || sub?.Info?.IsOutpost == true
               || (sub?.DockedTo.Any(s => s.Info.IsOutpost) ?? false);
    }

    private static void Prefix()
    {
        if (!IsInStation()) return;
        _savedMode = GameMain.LightManager.LosMode;
        GameMain.LightManager.LosMode = LosMode.None;
    }

    private static Exception Finalizer(Exception __exception)
    {
        if (_savedMode == null) return __exception;
        
        GameMain.LightManager.LosMode = _savedMode.Value;
        _savedMode = null;
        
        return __exception;
    }
}