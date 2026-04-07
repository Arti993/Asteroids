using System;
using Asteroids.Core.Installers.GameConfigSerialization;
using Asteroids.Data;
using Cysharp.Threading.Tasks;

namespace Asteroids.Core.Installers.GameConfig
{
    public sealed class GameDefinitionsRegistry : IGameDefinitionsRegistry
    {
        private readonly object _loadGate = new object();
        private UniTask? _ensureLoadedTask;

        private LoadedGameConfigs _definitions;

        public ShipConfig Ship => RequireDefinitions().Ship;

        public WeaponConfig Weapon => RequireDefinitions().Weapon;

        public AsteroidConfig Asteroid => RequireDefinitions().Asteroid;

        public UfoConfig Ufo => RequireDefinitions().Ufo;

        public EnemyWaveConfig EnemyWave => RequireDefinitions().EnemyWave;

        public EnemyScoreConfig EnemyScore => RequireDefinitions().EnemyScore;

        public UniTask EnsureLoadedAsync()
        {
            if (_definitions != null)
            {
                return UniTask.CompletedTask;
            }

            lock (_loadGate)
            {
                if (_definitions != null)
                {
                    return UniTask.CompletedTask;
                }

                _ensureLoadedTask ??= LoadDefinitionsOnceAsync();
                return _ensureLoadedTask.Value;
            }
        }

        private async UniTask LoadDefinitionsOnceAsync()
        {
            try
            {
                _definitions = await GameConfigLoader.LoadDefinitionsWithoutGameplayPrefabsAsync();
            }
            catch
            {
                lock (_loadGate)
                {
                    _ensureLoadedTask = null;
                }

                throw;
            }
        }

        private LoadedGameConfigs RequireDefinitions()
        {
            if (_definitions == null)
            {
                throw new InvalidOperationException();
            }

            return _definitions;
        }
    }
}
