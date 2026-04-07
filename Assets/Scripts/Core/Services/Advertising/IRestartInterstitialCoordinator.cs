using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Services.Advertising
{
    public interface IRestartInterstitialCoordinator
    {
        UniTask ShowBeforeRestartIfApplicableAsync();
    }
}
