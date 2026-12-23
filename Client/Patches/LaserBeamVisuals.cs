namespace BrightLasers.Patches;

using System.Collections.Generic;
using BepInEx.Configuration;
using Config;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using BeamInfo = RenderStackStructure.LaserBeamStructure.BeamInfo;

internal static class LaserBeamVisuals
{
    private static readonly int ColorID = Shader.PropertyToID("_Color");
    private static readonly int FactorID = Shader.PropertyToID("_Factor");
    private static readonly Dictionary<int, BeamState> ActiveBeams = new();
    private static LaserBeamColorCycle _colorCycle;
    private static float _cycleSpeed;

    internal static void Init(ConfigFile config, LaserBeamColorCycle colorCycle)
    {
        _colorCycle = colorCycle;
        UpdateColorCycle();
        config.SettingChanged += OnSettingChanged;
    }

    internal static void Add(LaserBeam laserBeam)
    {
        var info = laserBeam._beamInfo;
        if (info == null || laserBeam._laserBeamEffect == null)
        {
            return;
        }

        var id = laserBeam.GetInstanceID();
        if (!ActiveBeams.TryGetValue(id, out var beam))
        {
            beam = new BeamState(laserBeam, info);
            ActiveBeams.Add(id, beam);
        }

        ApplySettings(beam, false);
        UpdateColorCycle();
    }

    internal static void Remove(LaserBeam laserBeam)
    {
        if (!ActiveBeams.Remove(laserBeam.GetInstanceID(), out var beam))
        {
            return;
        }
        
        beam.SetIntensity(1f);
        UpdateColorCycle();
    }

    internal static void AnimateColors()
    {
        var color = GetCycleColor();
        foreach (var beam in ActiveBeams.Values)
        {
            beam.BeamBlock?.SetColor(ColorID, color);
            beam.PointBlock?.SetColor(ColorID, color);
        }
    }

    private static void OnSettingChanged(object sender, SettingChangedEventArgs args)
    {
        var updateWidth = args.ChangedSetting == BrightLasersConfig.Enable || args.ChangedSetting == BrightLasersConfig.BeamWidthMultiplier;
        if (MainThread.IsCurrent)
        {
            ApplySettings(updateWidth);
        }
        else
        {
            MainThread.Post(() => ApplySettings(updateWidth));
        }
    }

    private static void ApplySettings(bool updateWidth)
    {
        UpdateColorCycle();
        foreach (var beam in ActiveBeams.Values)
        {
            ApplySettings(beam, updateWidth);
        }
    }

    private static void ApplySettings(BeamState beam, bool updateWidth)
    {
        var enabled = BrightLasersConfig.Enable.Value;
        beam.SetIntensity(enabled ? BrightLasersConfig.IntensityMultiplier.Value : 1f);
        
        if (updateWidth)
        {
            var effect = beam.LaserBeam._laserBeamEffect;
            var beamSize = beam.Info.BeamSize;
            if (beamSize <= 0f)
            {
                beamSize = effect.Profile.BeamSize;
            }

            var multiplier = enabled ? BrightLasersConfig.BeamWidthMultiplier.Value : 1f;
            beam.Info.BeamMesh = effect.GetOrCreateBeamMesh(beamSize * multiplier);
        }

        Color? color = enabled switch
        {
            true when BrightLasersConfig.RGBCycle.Value => GetCycleColor(),
            true when BrightLasersConfig.OverrideLaserColor.Value => BrightLasersConfig.LaserColor.Value,
            _ => null
        };

        if (beam.BeamBlock != null)
        {
            var material = beam.Info.BeamMaterial;
            var beamColor = color;
            
            if (!beamColor.HasValue && enabled && BrightLasersConfig.EnableColorShift.Value)
            {
                beamColor = GetShiftedColor(material.GetColor(ColorID));
            }

            ApplyColor(beam.BeamBlock, material, beamColor);
            if (enabled || beam.BeamBlock.HasFloat(FactorID))
            {
                var factor = material.GetFloat(FactorID);
                beam.BeamBlock.SetFloat(FactorID, enabled ? factor * BrightLasersConfig.FactorMultiplier.Value : factor);
            }
        }

        ApplyColor(beam.PointBlock, beam.Info.PointMaterial, color);
    }

    private static void UpdateColorCycle()
    {
        _cycleSpeed = BrightLasersConfig.RGBCycleSpeed.Value;
        var enabled = ActiveBeams.Count > 0 && BrightLasersConfig.Enable.Value && BrightLasersConfig.RGBCycle.Value;
        
        if (_colorCycle.enabled != enabled)
        {
            _colorCycle.enabled = enabled;
        }
    }

    private static Color GetCycleColor()
    {
        var hue = (Time.time * _cycleSpeed) % 1f;
        return Color.HSVToRGB(hue, 1f, 1f);
    }

    private static Color GetShiftedColor(Color color)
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

        return color;
    }

    private static void ApplyColor(MaterialPropertyBlock block, Material material, Color? color)
    {
        if (block == null || material == null)
        {
            return;
        }

        if (color.HasValue)
        {
            block.SetColor(ColorID, color.Value);
        }
        else if (block.HasColor(ColorID))
        {
            block.SetColor(ColorID, material.GetColor(ColorID));
        }
    }

    private sealed class BeamState
    {
        private readonly float _intensityFactor;
        private readonly float _lightIntensity;
        private float _intensityMultiplier = 1f;

        internal readonly LaserBeam LaserBeam;
        internal readonly BeamInfo Info;
        internal readonly MaterialPropertyBlock BeamBlock;
        internal readonly MaterialPropertyBlock PointBlock;

        internal BeamState(LaserBeam laserBeam, BeamInfo info)
        {
            LaserBeam = laserBeam;
            Info = info;
            BeamBlock = info.BeamMaterial != null ? info.BeamBlock : null;
            PointBlock = info.PointMaterial != null ? info.PointBlock : null;
            _intensityFactor = laserBeam.IntensityFactor;
            _lightIntensity = laserBeam.LightIntensity;
        }

        internal void SetIntensity(float multiplier)
        {
            if (Mathf.Approximately(_intensityMultiplier, multiplier))
            {
                return;
            }

            LaserBeam.IntensityFactor = _intensityFactor * multiplier;
            LaserBeam.LightIntensity = _lightIntensity * multiplier;
            _intensityMultiplier = multiplier;
        }
    }
}
