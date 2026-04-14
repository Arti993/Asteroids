using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Asteroids.Gameplay.Enemies
{
    public class EnemyWaveRespawnTimer : IDisposable
    {
        private CancellationTokenSource _cancellationTokenSource;

        public bool IsRunning { get; private set; }

        public void Start(int delaySeconds, Action<int> onTick, Action onCompleted)
        {
            if (delaySeconds <= 0)
            {
                onCompleted?.Invoke();
                return;
            }

            Cancel();
            _cancellationTokenSource = new CancellationTokenSource();
            IsRunning = true;
            RunTimer(delaySeconds, onTick, onCompleted, _cancellationTokenSource.Token).Forget();
        }

        public void Cancel()
        {
            if (_cancellationTokenSource == null)
            {
                IsRunning = false;
                return;
            }

            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
            IsRunning = false;
        }

        public void Dispose()
        {
            Cancel();
        }

        private async UniTask RunTimer(
            int delaySeconds,
            Action<int> onTick,
            Action onCompleted,
            CancellationToken cancellationToken)
        {
            try
            {
                for (int secondsRemaining = delaySeconds; secondsRemaining > 0; secondsRemaining--)
                {
                    onTick?.Invoke(secondsRemaining);
                    await UniTask.Delay(
                        TimeSpan.FromSeconds(1),
                        cancellationToken: cancellationToken);
                }

                onCompleted?.Invoke();
            }
            catch (OperationCanceledException)
            {
                // Timer cancellation is an expected control-flow path.
            }
            finally
            {
                IsRunning = false;
            }
        }
    }
}
