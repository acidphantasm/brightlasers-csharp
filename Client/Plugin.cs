using System;
using BrightLasers.Patches;
using BrightLasers.VersionCheck;
using BepInEx;

namespace BrightLasers
{
    using Config;

    [BepInPlugin("com.acidphantasm.brightlasers", "acidphantasm-brightlasers", "3.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            if (!VersionChecker.CheckEftVersion(Logger, Info, Config))
            {
                throw new Exception($"Invalid EFT Version");
            }
            
            BrightLasersConfig.InitConfig(Config);
            
            new LaserBeamAwakePatch().Enable();
            new LaserBeamCreateLightPatch().Enable();
            new LaserBeamLateUpdatePatch().Enable();
        }
    }
}
