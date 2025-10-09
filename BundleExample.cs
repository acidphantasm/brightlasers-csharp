using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;

namespace _acidphantasm_brightlasers
{
    public record ModMetadata : AbstractModMetadata
    {
        public override string Name { get; init; } = "Bright Lasers";
        public override string Author { get; init; } = "acidphantasm";
        public override List<string>? Contributors { get; init; }
        public override SemanticVersioning.Version Version { get; init; } = new("2.0.0");
        public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
        
        
        public override List<string>? Incompatibilities { get; init; }
        public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
        public override string? Url { get; init; }
        public override bool? IsBundleMod { get; init; } = true;
        public override string? License { get; init; } = "MIT";
        public override string ModGuid { get; init; } = "com.acidphantasm.brightlasers";
    }

    [Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
    public class BundleExample(ISptLogger<BundleExample> logger) : IOnLoad
    {
        public Task OnLoad()
        {
            logger.Success("Bundle example loaded!");
            return Task.CompletedTask;
        }
    }
}
