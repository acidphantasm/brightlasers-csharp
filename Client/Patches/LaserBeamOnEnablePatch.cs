// ReSharper disable InconsistentNaming
namespace BrightLasers.Patches;

using System.Reflection;
using Config;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

internal class LaserBeamOnEnablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LaserBeam), nameof(LaserBeam.OnEnable));
    }

    [PatchPrefix]
    static void Prefix(LaserBeam __instance, out float? __state)
    {
        __state = null;

        var beamWidthMultiplier = BrightLasersConfig.BeamWidthMultiplier.Value;
        if (!BrightLasersConfig.Enable.Value || Mathf.Approximately(beamWidthMultiplier, 1f))
        {
            return;
        }

        var beamInfo = __instance._beamInfo;
        var laserBeamEffect = __instance._laserBeamEffect;
        if (beamInfo == null || laserBeamEffect == null)
        {
            return;
        }

        var beamSize = beamInfo.BeamSize;
        __state = beamSize;
        
        if (beamSize <= 0f)
        {
            beamSize = laserBeamEffect.Profile.BeamSize;
        }

        beamInfo.BeamSize = beamSize * beamWidthMultiplier;
    }

    [PatchPostfix]
    static void Postfix(LaserBeam __instance, float? __state)
    {
        if (__state.HasValue)
        {
            __instance._beamInfo.BeamSize = __state.Value;
        }

        LaserBeamVisuals.Add(__instance);
    }
}
