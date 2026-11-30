using System.Reflection;
using Barotrauma.Plugins;
using HarmonyLib;

namespace RevealOnArrival;

public class Plugin : IBarotraumaPlugin
{
    private Harmony _harmony;
    public void Init()
    {
        _harmony = new Harmony("tinygrox.BarotraumaMods.revealOutpost");
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    public void OnContentLoaded() { }

    public void Dispose()
    {
        _harmony.UnpatchSelf();
    }
}