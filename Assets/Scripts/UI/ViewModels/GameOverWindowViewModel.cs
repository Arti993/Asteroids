using Asteroids.Core.Services.GameNavigationService;
using Asteroids.Core.Services.PlayerRecordService;
using Asteroids.Core.Services.ScoreService;
using Asteroids.UI.Models;
using Cysharp.Threading.Tasks;
using UniRx;

namespace Asteroids.UI.ViewModels
{
    public class GameOverWindowViewModel : BaseWindowViewModel<GameOverWindowModel>, IFadingWindowViewModel
    {
        private readonly IGameNavigationService _gameNavigationService;
        private readonly IPlayerRecordService _playerRecordService;
        private readonly IScoreService _scoreService;

        public GameOverWindowViewModel(
            GameOverWindowModel model,
            IGameNavigationService gameNavigationService,
            IPlayerRecordService playerRecordService,
            IScoreService scoreService)
            : base(model)
        {
            _gameNavigationService = gameNavigationService;
            _playerRecordService = playerRecordService;
            _scoreService = scoreService;
        }

        public IReadOnlyReactiveProperty<int> Record => Model.Record;

        public IReadOnlyReactiveProperty<int> SessionScore => Model.SessionScore;

        public float FadeDurationSeconds => GameOverWindowModel.FadeDurationSeconds;

        public override void Open()
        {
            base.Open();
            Model.SetRecord(_playerRecordService.GetRecord());
            Model.SetSessionScore(_scoreService.GetCurrentScore());
        }

        public void Restart()
        {
            RestartAsync().Forget();
        }

        public void ExitToMenu()
        {
            ExitToMenuAsync().Forget();
        }

        private async UniTaskVoid RestartAsync()
        {
            await _gameNavigationService.RestartGameplayAsync();
        }

        private async UniTaskVoid ExitToMenuAsync()
        {
            await _gameNavigationService.GoToMainMenuAsync();
        }
    }
}

