using Asteroids.Data;

namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal sealed class EnemyScoreEntryDto
    {
        public EnemyScoreType ScoreType { get; set; }
        public int Points { get; set; }
    }
}
