namespace Asteroids.Core.Signals
{
    public class CloseWindowSignal
    {
        public CloseWindowSignal(WindowId windowId)
        {
            WindowId = windowId;
        }

        public WindowId WindowId { get; }
    }
}
