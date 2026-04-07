using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.Advertising
{
    public sealed class NoopRestartInterstitialCoordinator : IRestartInterstitialCoordinator
    {
        public UniTask ShowBeforeRestartIfApplicableAsync()
        {
            return UniTask.CompletedTask;
        }
    }
}
