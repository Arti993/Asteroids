namespace Asteroids.Core.Services.GameConfig
{
    public sealed class MainMenuPoolCleanupPolicy : IMainMenuPoolCleanupPolicy
    {
        private int _mainMenuEntryCount;

        public bool ConsumeDespawnPooledObjectsForThisMainMenuEntry()
        {
            _mainMenuEntryCount++;
            return _mainMenuEntryCount > 1;
        }
    }
}
