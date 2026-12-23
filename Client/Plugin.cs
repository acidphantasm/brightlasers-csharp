using System;
using BrightLasers.Patches;
using BrightLasers.VersionCheck;
using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace BrightLasers
{
    using Config;

    [BepInPlugin("com.acidphantasm.brightlasers", "acidphantasm-brightlasers", "4.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            if (!VersionChecker.CheckEftVersion(Log, MetadataHelper.GetMetadata(this), Config))
            {
                throw new Exception($"Invalid EFT Version");
            }
            
            BrightLasersConfig.InitConfig(Config);
            
            LaserBeamVisuals.Init(Config, AddComponent<LaserBeamColorCycle>());
            new LaserBeamOnEnablePatch().Enable();
            new LaserBeamOnDisablePatch().Enable();
        }
    }
}
