using Asteroids.Data;

namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class LoadedGameConfigs
    {
        internal LoadedGameConfigs(
            ShipConfig ship,
            WeaponConfig weapon,
            AsteroidConfig asteroid,
            UfoConfig ufo,
            EnemyWaveConfig enemyWave,
            EnemyScoreConfig enemyScore)
        {
            Ship = ship;
            Weapon = weapon;
            Asteroid = asteroid;
            Ufo = ufo;
            EnemyWave = enemyWave;
            EnemyScore = enemyScore;
        }

        internal ShipConfig Ship { get; }
        internal WeaponConfig Weapon { get; }
        internal AsteroidConfig Asteroid { get; }
        internal UfoConfig Ufo { get; }
        internal EnemyWaveConfig EnemyWave { get; }
        internal EnemyScoreConfig EnemyScore { get; }
    }
}
