using GameFactories = Asteroids.Core.Factories;
using Asteroids.Core.Bootstrap;
using Asteroids.Core.Spawning;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Signals;
using Asteroids.Data;
using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies;
using Asteroids.Gameplay.Enemies.Ufos;
using Asteroids.Gameplay.Ship;
using Asteroids.Gameplay.Signals;
using Asteroids.UI;
using Asteroids.UI.Models;
using Asteroids.UI.ViewModels;
using UnityEngine;
using Zenject;

namespace Asteroids.Core.Installers
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<GameFactories.IFactory<ReactiveMotorShipMovement>>()
                .FromMethod(CreateShipMovementPrefabFactory)
                .AsSingle();

            Container.Bind<ISpawner<ReactiveMotorShipMovement>>()
                .WithId(SpawnerId.ShipMovementPrefab)
                .FromMethod(CreateShipMovementSpawner)
                .AsSingle();

            Container.BindInterfacesTo<GameplayBootstrap>().AsSingle();
            Container.Bind<AsteroidSpawnPositionService>().AsSingle();
            Container.Bind<EnemyDeathHandler>().AsSingle();
            Container.Bind<UfoSpawnPositionService>().AsSingle();
            Container.Bind<AsteroidSpawner>().AsSingle();
            Container.Bind<IEnemyWaveSpawner>()
                .WithId(EnemyWaveSpawnerId.Asteroids)
                .To<AsteroidSpawner>()
                .FromResolve();
            Container.BindInterfacesAndSelfTo<UfoSpawner>().AsSingle();
            Container.Bind<IEnemyWaveSpawner>()
                .WithId(EnemyWaveSpawnerId.Ufos)
                .To<UfoSpawner>()
                .FromResolve();
            Container.BindInterfacesTo<EnemyWaveCycleService>().AsSingle();
            Container.BindInterfacesAndSelfTo<ShipSpawner>().AsSingle();
            Container.Bind<IPlayerLivesService>().To<PlayerLivesService>().AsSingle();
            Container.BindInterfacesTo<ShipLivesLifecycleHandler>().AsSingle();
            Container.BindInterfacesTo<GameplayEntryService>().AsSingle();
            Container.BindInterfacesTo<ShipTelemetryPublisher>().AsSingle();
            Container.BindInterfacesTo<HudTelemetryUpdater>().AsSingle();
            Container.BindInterfacesTo<GameOverTelemetryUpdater>().AsSingle();

            Container.BindInterfacesAndSelfTo<HudWindowModel>().AsSingle();
            Container.Bind<HudWindowViewModel>().AsSingle();
            Container.Bind<PauseWindowModel>().AsSingle();
            Container.Bind<PauseWindowViewModel>().AsSingle();
            Container.Bind<SettingsWindowModel>().AsSingle();
            Container.Bind<SettingsWindowViewModel>().AsSingle();
            Container.Bind<ControlsWindowModel>().AsSingle();
            Container.Bind<ControlsWindowViewModel>().AsSingle();
            Container.Bind<GameOverWindowModel>().AsSingle();
            Container.Bind<GameOverWindowViewModel>().AsSingle();

            Container.DeclareSignal<PlayerDiedSignal>();
            Container.DeclareSignal<ShipSpawnedSignal>();
            Container.DeclareSignal<WaveCountdownUpdatedSignal>().OptionalSubscriber();
        }

        private GameFactories.IFactory<ReactiveMotorShipMovement> CreateShipMovementPrefabFactory(
            InjectContext context)
        {
            ShipConfig shipConfig = context.Container.Resolve<ShipConfig>();
            GameObject shipPrefab = shipConfig.ShipPrefab;

            if (shipPrefab == null)
            {
                throw new System.InvalidOperationException();
            }

            if (shipPrefab.TryGetComponent(out ReactiveMotorShipMovement shipMovementPrefab) == false)
            {
                throw new System.InvalidOperationException();
            }

            SceneContextRegistry sceneContextRegistry = context.Container.Resolve<SceneContextRegistry>();

            return new GameFactories.PrefabFactory<ReactiveMotorShipMovement>(
                shipMovementPrefab,
                sceneContextRegistry);
        }

        private ISpawner<ReactiveMotorShipMovement> CreateShipMovementSpawner(InjectContext context)
        {
            GameFactories.IFactory<ReactiveMotorShipMovement> factory =
                context.Container.Resolve<GameFactories.IFactory<ReactiveMotorShipMovement>>();

            return new FactorySpawner<ReactiveMotorShipMovement>(factory);
        }
    }
}
