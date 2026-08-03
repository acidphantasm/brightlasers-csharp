using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;

namespace BrightLasers
{
    [Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
    public class BrightLasers() : IOnLoad
    {
        public Task OnLoadAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
