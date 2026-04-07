using System;

namespace Asteroids.Data
{
    [Serializable]
    public struct EnemyScoreEntry
    {
        public EnemyScoreType ScoreType;
        public int Points;
    }
}
