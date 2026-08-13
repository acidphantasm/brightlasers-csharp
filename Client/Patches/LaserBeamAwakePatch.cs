namespace BrightLasers.Patches;

using System.Reflection;
using Config;
using HarmonyLib;
using SPT.Reflection.Patching;

internal class LaserBeamAwakePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LaserBeam), nameof(LaserBeam.Awake));
    }

    [PatchPrefix]
    static void Prefix(LaserBeam __instance)
    {
        __instance.BeamSize *= BrightLasersConfig.BeamWidthMultiplier.Value;
    }
}
