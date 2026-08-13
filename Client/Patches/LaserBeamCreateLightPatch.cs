namespace BrightLasers.Patches;

using System.Reflection;
using Config;
using HarmonyLib;
using SPT.Reflection.Patching;
using UnityEngine;
using Object = UnityEngine.Object;

internal class LaserBeamCreateLightPatch : ModulePatch
{
    private static readonly int ColorID = Shader.PropertyToID("_Color");
    private static readonly int FactorID = Shader.PropertyToID("_Factor");
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LaserBeam), nameof(LaserBeam.CreateLight));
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

        var material = __instance.BeamMaterial;

        if (!material.name.EndsWith(" (BrightLasers)"))
        {
            material = Object.Instantiate(material);
            material.name += " (BrightLasers)";
            __instance.BeamMaterial = material;
        }

        var color = material.GetColor(ColorID);

        if (BrightLasersConfig.EnableColorShift.Value)
        {
            var colorShift = BrightLasersConfig.ColorShiftAmount.Value;

            if (color.r >= color.g && color.r >= color.b)
            {
                color.r = Mathf.Lerp(color.r, 1f, colorShift);
            }
            else if (color.g >= color.r && color.g >= color.b)
            {
                color.g = Mathf.Lerp(color.g, 1f, colorShift);
            }
            else
            {
                color.b = Mathf.Lerp(color.b, 1f, colorShift);
            }
        }

        material.SetColor(ColorID, color);

        var factor = material.GetFloat(FactorID);

        material.SetFloat(FactorID, factor * BrightLasersConfig.FactorMultiplier.Value);

        __instance.IntensityFactor *= BrightLasersConfig.IntensityMultiplier.Value;
        __instance.LightIntensity *= BrightLasersConfig.IntensityMultiplier.Value;
    }
}