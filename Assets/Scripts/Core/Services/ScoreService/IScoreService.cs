using UniRx;

namespace Asteroids.Core.Services.ScoreService
{
    public interface IScoreService
    {
        IReadOnlyReactiveProperty<int> CurrentScore { get; }
        int GetCurrentScore();
        void AddScore(int points);
        void ResetScore();
    }
}
