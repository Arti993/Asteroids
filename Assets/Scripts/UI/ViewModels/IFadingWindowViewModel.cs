namespace Asteroids.UI.ViewModels
{
    public interface IFadingWindowViewModel : IWindowViewModel
    {
        float FadeDurationSeconds { get; }
    }
}
