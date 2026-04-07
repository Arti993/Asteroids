using Asteroids.Core.Signals;
using Asteroids.UI.Models;
using Zenject;

namespace Asteroids.UI.ViewModels
{
    public class SettingsWindowViewModel : BaseWindowViewModel<SettingsWindowModel>
    {
        private readonly SignalBus _signalBus;

        public SettingsWindowViewModel(
            SettingsWindowModel model,
            SignalBus signalBus)
            : base(model)
        {
            _signalBus = signalBus;
        }

        public void RequestClose()
        {
            _signalBus.Fire(new CloseWindowSignal(WindowId.Settings));
        }

        public override void Close()
        {
            base.Close();
        }
    }
}

