using System;
using System.Collections.Generic;

namespace Asteroids.Data
{
    public sealed class EnemyScoreConfig
    {
        private readonly Dictionary<EnemyScoreType, int> _pointsByType;

        public EnemyScoreConfig(IReadOnlyList<EnemyScoreEntry> entries)
        {
            if (entries == null)
            {
                throw new ArgumentNullException(nameof(entries));
            }

            _pointsByType = new Dictionary<EnemyScoreType, int>();

            for (int i = 0; i < entries.Count; i++)
            {
                EnemyScoreEntry entry = entries[i];
                _pointsByType[entry.ScoreType] = entry.Points;
            }
        }

        public int GetPoints(EnemyScoreType scoreType)
        {
            return _pointsByType.TryGetValue(scoreType, out int points) ? points : 0;
        }
    }
}
