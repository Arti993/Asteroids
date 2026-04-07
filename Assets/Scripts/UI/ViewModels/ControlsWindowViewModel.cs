using Asteroids.Core.Services.Controls;
using Asteroids.Core.Signals;
using Asteroids.UI.Models;
using Zenject;

namespace Asteroids.UI.ViewModels
{
    public class ControlsWindowViewModel : BaseWindowViewModel<ControlsWindowModel>, IFadingWindowViewModel
    {
        private readonly IGameplayControlsPlatformProvider _controlsPlatformProvider;
        private readonly SignalBus _signalBus;

        public ControlsWindowViewModel(
            ControlsWindowModel model,
            IGameplayControlsPlatformProvider controlsPlatformProvider,
            SignalBus signalBus)
            : base(model)
        {
            _controlsPlatformProvider = controlsPlatformProvider;
            _signalBus = signalBus;
        }

        public bool UseMobileControls => _controlsPlatformProvider.UseMobileControls;
        public float FadeDurationSeconds => ControlsWindowModel.FadeDurationSeconds;

        public void RequestClose()
        {
            _signalBus.Fire(new CloseWindowSignal(WindowId.Controls));
        }
    }
}

