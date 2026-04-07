using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;
using Zenject;

namespace Asteroids.Core.Services.GameStatesService
{
    public class GameStateSceneOrchestrator
    {
        private readonly SceneContextRegistry _sceneContextRegistry;

        public GameStateSceneOrchestrator(SceneContextRegistry sceneContextRegistry)
        {
            _sceneContextRegistry = sceneContextRegistry;
        }

        public async UniTask<Scene> EnsureActiveSceneAsync(string sceneName, UniTask loadSceneTask)
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.name == sceneName)
            {
                return scene;
            }

            await loadSceneTask;
            return SceneManager.GetActiveScene();
        }

        public UniTask WaitForSceneContextAsync(Scene scene)
        {
            return UniTask.WaitUntil(() => _sceneContextRegistry.TryGetSceneContextForScene(scene) != null);
        }

        public DiContainer GetContainer(Scene scene)
        {
            return _sceneContextRegistry.GetContainerForScene(scene);
        }
    }
}
