using Asteroids.Core.Bootstrap;
using Asteroids.UI.Models;
using Asteroids.UI.ViewModels;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class MenuInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<MainMenuBootstrap>().AsSingle();
            Container.Bind<MainMenuWindowModel>().AsSingle();
            Container.Bind<MainMenuWindowViewModel>().AsSingle();
            Container.Bind<ControlsWindowModel>().AsSingle();
            Container.Bind<ControlsWindowViewModel>().AsSingle();
        }
    }
}
