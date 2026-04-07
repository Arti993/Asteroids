using System;
using Asteroids.Core.Constants;
using Asteroids.Core.Services.ScreenFadeService;
using Asteroids.Core.Spawning;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Asteroids.Core.Services.SceneLoadingService
{
    public class SceneLoadingService : ISceneLoadingService
    {
        private readonly IScreenFadeService _screenFade;
        private readonly LazyInject<IPooledObjectsCleanupService> _pooledObjectsCleanupService;

        [Inject]
        public SceneLoadingService(
            IScreenFadeService screenFade,
            LazyInject<IPooledObjectsCleanupService> pooledObjectsCleanupService)
        {
            _screenFade = screenFade;
            _pooledObjectsCleanupService = pooledObjectsCleanupService;
        }

        public void LoadMenu()
        {
            if (IsActiveScene(SceneNames.MenuScene.ToString()))
            {
                return;
            }

            SceneManager.LoadScene(SceneNames.MenuScene.ToString());
        }

        public void LoadGameplay()
        {
            if (IsActiveScene(SceneNames.GameplayScene.ToString()))
            {
                return;
            }

            SceneManager.LoadScene(SceneNames.GameplayScene.ToString());
        }

        public void ReloadGameplay()
        {
            SceneManager.LoadScene(SceneNames.GameplayScene.ToString());
        }

        public void Quit()
        {
#if UNITY_EDITOR
            var editorApplication = Type.GetType("UnityEditor.EditorApplication, UnityEditor");
            editorApplication?.GetProperty("isPlaying")?.SetValue(null, false);
#else
            Application.Quit();
#endif
        }

        public async UniTask LoadMenuAsync()
        {
            if (IsActiveScene(SceneNames.MenuScene.ToString()))
            {
                return;
            }

            Time.timeScale = 0f;
            await _screenFade.FadeOutAsync();
            _pooledObjectsCleanupService.Value.DespawnAllActive();

            try
            {
                await SceneManager.LoadSceneAsync(SceneNames.MenuScene.ToString()).ToUniTask();
            }
            finally
            {
                await _screenFade.FadeInAsync();
            }
        }

        public async UniTask LoadMenuInitialAsync()
        {
            if (IsActiveScene(SceneNames.MenuScene.ToString()))
            {
                return;
            }

            _screenFade.SnapToBlack();

            try
            {
                await SceneManager.LoadSceneAsync(SceneNames.MenuScene.ToString()).ToUniTask();
            }
            finally
            {
                await _screenFade.FadeInAfterSnapAsync();
            }
        }

        public async UniTask LoadGameplayAsync()
        {
            if (IsActiveScene(SceneNames.GameplayScene.ToString()))
            {
                return;
            }

            await ReloadGameplayAsync();
        }

        public async UniTask ReloadGameplayAsync()
        {
            Time.timeScale = 0f;
            await _screenFade.FadeOutAsync();
            _pooledObjectsCleanupService.Value.DespawnAllActive();

            try
            {
                await SceneManager.LoadSceneAsync(SceneNames.GameplayScene.ToString()).ToUniTask();
            }
            finally
            {
                await _screenFade.FadeInAsync();
            }
        }

        private bool IsActiveScene(string sceneName)
        {
            return SceneManager.GetActiveScene().name == sceneName;
        }
    }
}
