using Asteroids.Core.Services.GameConfig;
using Asteroids.Data;

namespace Asteroids.Core.Installers.GameConfig
{
    public interface IGameDefinitionsRegistry : IGameDefinitionsLoadPhase
    {
        ShipConfig Ship { get; }

        WeaponConfig Weapon { get; }

        AsteroidConfig Asteroid { get; }

        UfoConfig Ufo { get; }

        EnemyWaveConfig EnemyWave { get; }

        EnemyScoreConfig EnemyScore { get; }
    }
}
