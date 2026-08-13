namespace BrightLasers.Config;

using System;
using BepInEx.Configuration;
using UnityEngine;

internal static class BrightLasersConfig
{
    private static int _loadOrder = 100;

    private const string ConfigGeneral = "1. General";
    public static ConfigEntry<bool> Enable;
    public static ConfigEntry<float> BeamWidthMultiplier;
    public static ConfigEntry<float> IntensityMultiplier;
    public static ConfigEntry<float> FactorMultiplier;
    
    private const string ConfigColor = "2. Color";
    public static ConfigEntry<bool> OverrideLaserColor;
    public static ConfigEntry<Color> LaserColor;
    public static ConfigEntry<bool> RGBCycle;
    public static ConfigEntry<float> RGBCycleSpeed;
    public static ConfigEntry<bool> EnableColorShift;
    public static ConfigEntry<float> ColorShiftAmount;

    public static void InitConfig(ConfigFile config)
    {
        Enable = config.Bind(ConfigGeneral, "Enable Mod", true, new ConfigDescription("Enable or disable BrightLasers.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        BeamWidthMultiplier = config.Bind(ConfigGeneral, "Beam Width Multiplier", 2f, new ConfigDescription("Multiplier applied to the width of the laser beam.", new AcceptableValueRange<float>(1f, 10f), new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        IntensityMultiplier = config.Bind(ConfigGeneral, "Intensity Multiplier", 2f, new ConfigDescription("Multiplier applied to the laser's visual and light intensity.", new AcceptableValueRange<float>(0.1f, 10f), new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        FactorMultiplier = config.Bind(ConfigGeneral, "Factor Multiplier", 2f, new ConfigDescription("Multiplier applied to the laser material's _Factor value.", new AcceptableValueRange<float>(0.1f, 10f), new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        
        OverrideLaserColor = config.Bind(ConfigColor, "Override Laser Color", false, new ConfigDescription("Override the original laser color with the configured custom color.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        LaserColor = config.Bind(ConfigColor, "Laser Color", new Color(1f, 0f, 0f, 1f), new ConfigDescription("Color used when Override Laser Color is enabled.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        RGBCycle = config.Bind(ConfigColor, "RGB Cycle", false, new ConfigDescription("Continuously cycle the laser color through the RGB spectrum. This overrides the custom laser color.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        RGBCycleSpeed = config.Bind(ConfigColor, "RGB Cycle Speed", 0.1f, new ConfigDescription("Speed of the RGB color cycle.", new AcceptableValueRange<float>(0.01f, 2f), new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        EnableColorShift = config.Bind(ConfigColor, "Enable Original Color Shift", true, new ConfigDescription("Shift the original laser color toward its dominant color channel. This is ignored when Override Laser Color or RGB Cycle is enabled.", null, new ConfigurationManagerAttributes { Order = _loadOrder-- }));
        ColorShiftAmount = config.Bind(ConfigColor, "Original Color Shift Amount", 0.35f, new ConfigDescription("Amount to shift the original laser color toward its dominant channel.", new AcceptableValueRange<float>(0f, 1f), new ConfigurationManagerAttributes { Order = _loadOrder-- }));
    }
}