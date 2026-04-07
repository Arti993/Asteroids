using UniRx;

namespace Asteroids.UI.Models
{
    public class GameOverWindowModel : BaseWindowModel
    {
        public const float FadeDurationSeconds = 0.35f;

        private readonly ReactiveProperty<int> _record = new ReactiveProperty<int>();
        private readonly ReactiveProperty<int> _sessionScore = new ReactiveProperty<int>();

        public IReadOnlyReactiveProperty<int> Record => _record;

        public IReadOnlyReactiveProperty<int> SessionScore => _sessionScore;

        public override void Dispose()
        {
            base.Dispose();
            _record.Dispose();
            _sessionScore.Dispose();
        }

        public void SetRecord(int value)
        {
            _record.Value = value;
        }

        public void SetSessionScore(int value)
        {
            _sessionScore.Value = value;
        }
    }
}

