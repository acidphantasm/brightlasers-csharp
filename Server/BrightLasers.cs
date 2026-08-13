namespace BrightLasers;

using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Services;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class BrightLasers(ISptLogger<BrightLasers> logger) : IOnLoad {

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        if (string.IsNullOrEmpty(assemblyDirectory))
        {
            logger.Error("BrightLasers says you done messed up. I don't know how, but you did.");

            return Task.CompletedTask;
        }

        var bundlesJson = Path.Combine(assemblyDirectory, "bundles.json");
        var bundlesDirectory = Path.Combine(assemblyDirectory, "bundles");

        if (File.Exists(bundlesJson) || Directory.Exists(bundlesDirectory))
        {
            logger.Error("============================================================");
            logger.Error("BrightLasers contains legacy bundle files.");
            logger.Error("Delete 'bundles.json' and the 'bundles' directory from:");
            logger.Error(assemblyDirectory);
            logger.Error("============================================================");
        }

        return Task.CompletedTask;
    }
}
