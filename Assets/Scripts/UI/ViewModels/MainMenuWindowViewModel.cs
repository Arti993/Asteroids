using Asteroids.Core.Services.GameNavigationService;
using Asteroids.Core.Signals;
using Asteroids.UI.Models;
using Cysharp.Threading.Tasks;
using Zenject;

namespace Asteroids.UI.ViewModels
{
    public class MainMenuWindowViewModel : BaseWindowViewModel<MainMenuWindowModel>
    {
        private readonly IGameNavigationService _gameNavigationService;
        private readonly SignalBus _signalBus;

        public MainMenuWindowViewModel(
            MainMenuWindowModel model,
            IGameNavigationService gameNavigationService,
            SignalBus signalBus)
            : base(model)
        {
            _gameNavigationService = gameNavigationService;
            _signalBus = signalBus;
        }

        public void StartGame()
        {
            _gameNavigationService.StartGameFromMenuAsync().Forget();
        }

        public void OpenSettings()
        {
            // Будет реализовано позже, когда настроим окно настроек
        }

        public void OpenControls()
        {
            _signalBus.Fire(new OpenWindowSignal(WindowId.Controls));
        }

        public void ExitGame()
        {
            _gameNavigationService.QuitApplication();
        }
    }
}
