using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace Asteroids.Core.Utilities
{
    public static class TweenAsyncUtility
    {
        public static UniTask WaitForCompletionAsync(Tween tween)
        {
            if (tween == null || tween.IsActive() == false)
            {
                return UniTask.CompletedTask;
            }

            UniTaskCompletionSource completion = new UniTaskCompletionSource();
            tween.OnComplete(() => completion.TrySetResult());
            tween.OnKill(() => completion.TrySetResult());
            return completion.Task;
        }
    }
}
