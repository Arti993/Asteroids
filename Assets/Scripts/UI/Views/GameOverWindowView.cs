using Asteroids.UI.ViewModels;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Asteroids.UI.Views
{
    public class GameOverWindowView : FadingWindowView<GameOverWindowViewModel>
    {
        [SerializeField] private TMP_Text _recordText;
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _exitButton;

        [Inject]
        public override void Construct(GameOverWindowViewModel viewModel)
        {
            base.Construct(viewModel);
            InitializeFadingRoot();
        }

        protected override void BindEvents()
        {
            ViewModel.Record
                .Subscribe(record =>
                {
                    if (_recordText != null)
                    {
                        _recordText.text = $"Record: {record}";
                    }
                })
                .AddTo(Disposables);

            ViewModel.SessionScore
                .Subscribe(score =>
                {
                    if (_scoreText != null)
                    {
                        _scoreText.text = $"Score: {score}";
                    }
                })
                .AddTo(Disposables);

            BindProtectedClicks(
                (_restartButton, OnRestartButtonClicked),
                (_exitButton, OnExitButtonClicked));
        }

        private void OnRestartButtonClicked()
        {
            ViewModel.Restart();
        }

        private void OnExitButtonClicked()
        {
            ViewModel.ExitToMenu();
        }
    }
}
