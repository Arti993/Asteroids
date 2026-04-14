using System;
using System.Collections.Generic;
using Asteroids.Core.GameSession;
using Asteroids.Core.Installers.GameConfig;
using Asteroids.Core.Services.Advertising;
using Asteroids.Core.Services.CameraProvider;
using Asteroids.Core.Services;
using Asteroids.Core.Services.GameConfig;
using Asteroids.Core.Services.GameNavigationService;
using Asteroids.Core.Services.GameStatesService;
using Asteroids.Core.Services.PooledObjectsCleanup;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Services.PlayerRecordService;
using Asteroids.Core.Services.SceneLoadingService;
using Asteroids.Core.Services.ScreenFadeService;
using Asteroids.Core.Services.ScoreService;
using Asteroids.Core.Signals;
using Asteroids.Core.Spawning;
using Asteroids.Data;
using Asteroids.Gameplay.Enemies;
using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies.Ufos;
using Asteroids.Gameplay.Damage;
using Asteroids.Gameplay.Spawners;
using Asteroids.Gameplay.Weapons;
using Asteroids.Gameplay.Viewport;
using Asteroids.UI;
using Asteroids.UI.Views;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class ProjectInstaller : MonoInstaller
    {
        private const string AsteroidBigPool = "AsteroidBigPool";
        private const string AsteroidMiniPool = "AsteroidMiniPool";
        private const string AsteroidBigExplosionPool = "AsteroidBigExplosionPool";
        private const string AsteroidMiniExplosionPool = "AsteroidMiniExplosionPool";
        private const string UfoPool = "UfoPool";
        private const string UfoRocketProjectilePool = "UfoRocketProjectilePool";
        private const string ShipExplosionPool = "ShipExplosionPool";
        private const string RocketProjectilePool = "RocketProjectilePool";
        private const string LaserProjectilePool = "LaserProjectilePool";

        [SerializeField] private MainMenuWindowView _mainMenuWindowPrefab;
        [SerializeField] private HudWindowView _hudWindowPrefab;
        [SerializeField] private PauseWindowView _pauseWindowPrefab;
        [SerializeField] private SettingsWindowView _settingsWindowPrefab;
        [SerializeField] private GameOverWindowView _gameOverWindowPrefab;
        [SerializeField] private ControlsWindowView _controlsWindowPrefab;

        public override void InstallBindings()
        {
            Container.Bind<IGameDefinitionsRegistry>().To<GameDefinitionsRegistry>().AsSingle();
            Container.Bind<IGameDefinitionsLoadPhase>()
                .FromMethod(context => context.Container.Resolve<IGameDefinitionsRegistry>())
                .AsSingle();
            Container.Bind<IGameplayConfigPrefabHydrator>().To<GameplayConfigPrefabHydrator>().AsSingle();
            Container.Bind<IMainMenuPoolCleanupPolicy>().To<MainMenuPoolCleanupPolicy>().AsSingle();
            Container.Bind<ICameraProvider>().To<MainCameraProvider>().AsSingle();

            Container.BindInterfacesAndSelfTo<AsteroidPhysicsStepCoordinator>().AsSingle();
            Container.Bind<IPooledSpawnerFactory>().To<PooledSpawnerFactory>().AsSingle();
            Container.Bind<IPooledObjectsCleanupService>().To<PooledObjectsCleanupService>().AsSingle();
            Container.Bind<ViewportSpawnBandService>().AsSingle();
            Container.Bind<EffectsService>().AsSingle();
            Container.Bind<EnemySpawnWaveValidator>().AsSingle();
            Container.Bind<EnemyDeathHandler>().AsSingle();
            Container.Bind<IAsteroidMiniActiveRegistry>().To<AsteroidMiniActiveRegistry>().AsSingle();
            Container.Bind<IEnemyActivityTracker>().To<EnemyActivityTracker>().AsSingle();
            Container.Bind<AsteroidMiniSplitSpawner>().AsTransient();
            Container.Bind<IHealthDeathObserverFactory>().To<HealthDeathObserverFactory>().AsSingle();
            Container.Bind<IHealthDeathPolicy>().To<HealthDeathPolicy>().AsSingle();

            Container.Bind<ShipConfig>().FromMethod(ctx => ctx.Container.Resolve<IGameDefinitionsRegistry>().Ship).AsSingle();
            Container.Bind<PlayerLivesSettings>()
                .FromMethod(ctx => new PlayerLivesSettings(ctx.Container.Resolve<IGameDefinitionsRegistry>().Ship.InitialLives))
                .AsSingle();

            Container.Bind<EnemyWaveConfig>().FromMethod(ctx => ctx.Container.Resolve<IGameDefinitionsRegistry>().EnemyWave).AsSingle();
            Container.Bind<EnemyScoreConfig>().FromMethod(ctx => ctx.Container.Resolve<IGameDefinitionsRegistry>().EnemyScore).AsSingle();
            Container.Bind<AsteroidConfig>().FromMethod(ctx => ctx.Container.Resolve<IGameDefinitionsRegistry>().Asteroid).AsSingle();
            BindAsteroidSpawners();

            Container.Bind<UfoConfig>().FromMethod(ctx => ctx.Container.Resolve<IGameDefinitionsRegistry>().Ufo).AsSingle();
            BindUfoSpawners();

            Container.Bind<WeaponConfig>().FromMethod(ctx => ctx.Container.Resolve<IGameDefinitionsRegistry>().Weapon).AsSingle();
            BindPlayerWeaponSpawners();

            SignalBusInstaller.Install(Container);

            DeclareSignals();

            Container.Bind<IScreenFadeService>().To<ScreenFadeService>().AsSingle();
            Container.BindInterfacesTo<SceneLoadingService>().AsSingle();
            Container.Bind<GameStateSceneOrchestrator>().AsSingle();
            Container.BindInterfacesTo<PlayerRecordService>().AsSingle();
            Container.BindInterfacesTo<ScoreService>().AsSingle();
            Container.Bind<IGameState>().WithId(GameState.Boot).To<BootGameState>().AsSingle();
            Container.Bind<IGameState>().WithId(GameState.MainMenu).To<MainMenuGameState>().AsSingle();
            Container.Bind<IGameState>().WithId(GameState.Gameplay).To<GameplayGameState>().AsSingle();
            Container.Bind<IGameState>().WithId(GameState.Pause).To<PauseGameState>().AsSingle();
            Container.Bind<IGameState>().WithId(GameState.GameOver).To<GameOverGameState>().AsSingle();
            Container.BindInterfacesTo<GameStateService>().AsSingle();
            Container.BindInterfacesTo<GameNavigationService>().AsSingle();
            Container.Bind<IRestartInterstitialCoordinator>().To<YgRestartInterstitialCoordinator>().AsSingle();

            BindUiPrefabsAndSignals();
        }

        private void BindAsteroidSpawners()
        {
            Container.Bind<AsteroidBigSpawner>()
                .FromMethod(context => new AsteroidBigSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    AsteroidBigPool,
                    c => c.Container.Resolve<AsteroidConfig>().AsteroidPrefab.GetComponent<AsteroidMovement>(),
                    c => Mathf.Max(c.Container.Resolve<EnemyWaveConfig>().InitialAsteroidsPerWave, 1))))
                .AsSingle();
            Container.Bind<AsteroidMiniSpawner>()
                .FromMethod(context => new AsteroidMiniSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    AsteroidMiniPool,
                    c => c.Container.Resolve<AsteroidConfig>().AsteroidMiniPrefab.GetComponent<AsteroidMovement>(),
                    c => Mathf.Max(c.Container.Resolve<AsteroidConfig>().AsteroidMiniPoolSize, 1))))
                .AsSingle();
            Container.Bind<AsteroidBigExplosionSpawner>()
                .FromMethod(context => new AsteroidBigExplosionSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    AsteroidBigExplosionPool,
                    c => c.Container.Resolve<AsteroidConfig>().BigExplosionPrefab.GetComponent<PooledParticleEffect>(),
                    c => Mathf.Max(c.Container.Resolve<EnemyWaveConfig>().InitialAsteroidsPerWave, 1))))
                .AsSingle();
            Container.Bind<AsteroidMiniExplosionSpawner>()
                .FromMethod(context => new AsteroidMiniExplosionSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    AsteroidMiniExplosionPool,
                    c => c.Container.Resolve<AsteroidConfig>().MiniExplosionPrefab.GetComponent<PooledParticleEffect>(),
                    c => Mathf.Max(c.Container.Resolve<AsteroidConfig>().AsteroidMiniPoolSize, 1))))
                .AsSingle();
            Container.Bind<ShipExplosionSpawner>()
                .FromMethod(context => new ShipExplosionSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    ShipExplosionPool,
                    c => c.Container.Resolve<AsteroidConfig>().BigExplosionPrefab.GetComponent<PooledParticleEffect>(),
                    c => Mathf.Max(c.Container.Resolve<PlayerLivesSettings>().InitialLives, 1))))
                .AsSingle();
        }

        private void BindUfoSpawners()
        {
            Container.Bind<UfoMovementSpawner>()
                .FromMethod(context => new UfoMovementSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    UfoPool,
                    c => c.Container.Resolve<UfoConfig>().UfoPrefab.GetComponent<UfoMovement>(),
                    c => Mathf.Max(c.Container.Resolve<UfoConfig>().PoolSize, 1))))
                .AsSingle();
            Container.Bind<UfoRocketSpawner>()
                .FromMethod(context => new UfoRocketSpawner(CreateCachedPooledSpawnerFromContext(
                    context,
                    UfoRocketProjectilePool,
                    c => c.Container.Resolve<UfoConfig>().RocketPrefab.GetComponent<RocketProjectile>(),
                    c => Mathf.Max(c.Container.Resolve<UfoConfig>().RocketPoolSize, 1))))
                .AsSingle();
        }

        private void BindPlayerWeaponSpawners()
        {
            BindSinglePooledSpawnerFromContext<RocketProjectile>(
                RocketProjectilePool,
                c => c.Container.Resolve<WeaponConfig>().RocketPrefab.GetComponent<RocketProjectile>(),
                c => Mathf.Max(c.Container.Resolve<WeaponConfig>().RocketPoolSize, 1));

            BindSinglePooledSpawnerFromContext<LaserProjectile>(
                LaserProjectilePool,
                c => c.Container.Resolve<WeaponConfig>().LaserPrefab.GetComponent<LaserProjectile>(),
                c => Mathf.Max(c.Container.Resolve<WeaponConfig>().LaserPoolSize, 1));
        }

        private void DeclareSignals()
        {
            Container.DeclareSignal<GameOverSignal>();
        }

        private void BindUiPrefabsAndSignals()
        {
            Dictionary<WindowId, IWindowView> prefabsByWindowId = new Dictionary<WindowId, IWindowView>();

            TryAddWindowPrefab(prefabsByWindowId, WindowId.MainMenu, _mainMenuWindowPrefab);
            TryAddWindowPrefab(prefabsByWindowId, WindowId.Hud, _hudWindowPrefab);
            TryAddWindowPrefab(prefabsByWindowId, WindowId.Pause, _pauseWindowPrefab);
            TryAddWindowPrefab(prefabsByWindowId, WindowId.Settings, _settingsWindowPrefab);
            TryAddWindowPrefab(prefabsByWindowId, WindowId.GameOver, _gameOverWindowPrefab);
            TryAddWindowPrefab(prefabsByWindowId, WindowId.Controls, _controlsWindowPrefab);

            IUiWindowPrefabRegistry windowPrefabRegistry = new UiWindowPrefabRegistry(prefabsByWindowId);
            Container.Bind<IUiWindowPrefabRegistry>().FromInstance(windowPrefabRegistry).AsSingle();

            Container.DeclareSignal<OpenWindowSignal>();
            Container.DeclareSignal<CloseWindowSignal>();
        }

        private void TryAddWindowPrefab(
            Dictionary<WindowId, IWindowView> prefabsByWindowId,
            WindowId windowId,
            IWindowView prefab)
        {
            if (prefab == null)
            {
                return;
            }

            prefabsByWindowId[windowId] = prefab;
        }

        private ISpawner<TComponent> CreateCachedPooledSpawnerFromContext<TComponent>(
            InjectContext context,
            string poolName,
            Func<InjectContext, TComponent> prefabProvider,
            Func<InjectContext, int> poolSizeProvider)
            where TComponent : Component
        {
            IPooledSpawnerFactory pooledSpawnerFactory = context.Container.Resolve<IPooledSpawnerFactory>();
            TComponent prefab = prefabProvider(context);
            int poolSize = Mathf.Max(poolSizeProvider(context), 1);
            return pooledSpawnerFactory.Create(prefab, poolName, poolSize);
        }

        private void BindSinglePooledSpawnerFromContext<TComponent>(
            string poolName,
            Func<InjectContext, TComponent> prefabProvider,
            Func<InjectContext, int> poolSizeProvider)
            where TComponent : Component
        {
            Container.Bind<ISpawner<TComponent>>()
                .FromMethod(context =>
                {
                    IPooledSpawnerFactory pooledSpawnerFactory = context.Container.Resolve<IPooledSpawnerFactory>();
                    TComponent prefab = prefabProvider(context);
                    int poolSize = Mathf.Max(poolSizeProvider(context), 1);
                    return pooledSpawnerFactory.Create(prefab, poolName, poolSize);
                })
                .AsSingle();
        }
    }
}
