// ReSharper disable InconsistentNaming
namespace BrightLasers.Patches;

using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

internal class LaserBeamOnDisablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LaserBeam), nameof(LaserBeam.OnDisable));
    }

    [PatchPostfix]
    static void Postfix(LaserBeam __instance)
    {
        LaserBeamVisuals.Remove(__instance);
    }
}
