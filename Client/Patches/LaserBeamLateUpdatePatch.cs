namespace BrightLasers.Patches;

using System.Reflection;
using Config;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;

internal class LaserBeamLateUpdatePatch : ModulePatch
{
    private static readonly int ColorID = Shader.PropertyToID("_Color");
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LaserBeam), nameof(LaserBeam.LateUpdate));
    }

    [PatchPostfix]
    static void Postfix(LaserBeam __instance)
    {
        if (!BrightLasersConfig.Enable.Value)
        {
            return;
        }

        if (__instance.BeamMaterial == null)
        {
            return;
        }

        if (!BrightLasersConfig.OverrideLaserColor.Value && !BrightLasersConfig.RGBCycle.Value)
        {
            return;
        }

        var color = GetColor();
        __instance.BeamMaterial.SetColor(ColorID, color);

        if (__instance.PointMaterial != null)
        {
            __instance.PointMaterial.SetColor(ColorID, color);
        }
    }

    private static Color GetColor()
    {
        if (BrightLasersConfig.RGBCycle.Value)
        {
            var hue = (Time.time * BrightLasersConfig.RGBCycleSpeed.Value) % 1f;

            return Color.HSVToRGB(hue, 1f, 1f);
        }

        return BrightLasersConfig.LaserColor.Value;
    }
}
