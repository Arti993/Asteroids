using Asteroids.Core.Signals;
using Asteroids.UI;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class UiWindowsSceneInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<UiWindowsParent>().FromComponentInHierarchy().AsSingle();
            Container.BindInterfacesAndSelfTo<UiWindowsController>().AsSingle();

            Container.BindSignal<OpenWindowSignal>()
                .ToMethod<UiWindowsController>((controller, signal) => controller.OpenWindowAsync(signal.WindowId).Forget())
                .FromResolve();

            Container.BindSignal<CloseWindowSignal>()
                .ToMethod<UiWindowsController>((controller, signal) => controller.CloseWindowAsync(signal.WindowId).Forget())
                .FromResolve();
        }
    }
}
