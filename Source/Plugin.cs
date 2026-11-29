using System.Linq;
using System.Reflection;
using Barotrauma.Lights;
using Barotrauma.LuaCs;
using HarmonyLib;

namespace RevealOnArrival;

public sealed class Plugin : IAssemblyPlugin
{
    public void Initialize() => new Harmony("reveal-on-arrival.outpost").PatchAll(Assembly.GetExecutingAssembly());
    public void PreInitPatching() { }
    public void OnLoadCompleted() { }
    public void Dispose() { }
}