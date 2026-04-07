using Asteroids.Core.Services.GameStatesService;
using Zenject;

namespace Asteroids.Core.Bootstrap
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<BootstrapRunner>().AsSingle();
        }
    }
}
