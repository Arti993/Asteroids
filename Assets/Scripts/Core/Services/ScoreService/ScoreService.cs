using UniRx;

namespace Asteroids.Core.Services.ScoreService
{
    public class ScoreService : IScoreService
    {
        private readonly ReactiveProperty<int> _currentScore = new ReactiveProperty<int>();

        public IReadOnlyReactiveProperty<int> CurrentScore => _currentScore;

        public int GetCurrentScore()
        {
            return _currentScore.Value;
        }

        public void AddScore(int points)
        {
            if (points <= 0)
            {
                return;
            }

            _currentScore.Value += points;
        }

        public void ResetScore()
        {
            _currentScore.Value = 0;
        }
    }
}