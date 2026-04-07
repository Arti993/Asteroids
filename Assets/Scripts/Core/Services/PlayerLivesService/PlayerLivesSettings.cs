namespace Asteroids.Core.Services.PlayerLivesService
{
    public class PlayerLivesSettings
    {
        public PlayerLivesSettings(int initialLives)
        {
            InitialLives = initialLives < 1 ? 1 : initialLives;
        }

        public int InitialLives { get; }
    }
}
