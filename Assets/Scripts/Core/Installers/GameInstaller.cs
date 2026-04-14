using Asteroids.Core.Bootstrap;
using GameFactories = Asteroids.Core.Factories;
using Asteroids.Core.Services.GameplayEntry;
using Asteroids.Core.Spawning;
using Asteroids.Core.Services.PlayerLivesService;
using Asteroids.Core.Signals;
using Asteroids.Data;
using Asteroids.Gameplay.Enemies;
using Asteroids.Gameplay.Enemies.Asteroids;
using Asteroids.Gameplay.Enemies.Ufos;
using Asteroids.Gameplay.Signals;
using Asteroids.Gameplay.Ship;
using Asteroids.Gameplay.Spawners;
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
            BindShipSpawners();
            BindGameplayServices();
            BindUiModels();
            DeclareGameplaySignals();
        }

        private void BindShipSpawners()
        {
            Container.Bind<GameFactories.IFactory<ReactiveMotorShipMovement>>()
                .FromMethod(CreateShipMovementPrefabFactory)
                .AsSingle();

            Container.Bind<ShipMovementSpawner>()
                .FromMethod(context => new ShipMovementSpawner(CreateShipMovementSpawner(context)))
                .AsSingle();
        }

        private void BindGameplayServices()
        {
            Container.BindInterfacesTo<GameplayBootstrap>().AsSingle();
            Container.Bind<AsteroidSpawnPositionService>().AsSingle();
            Container.Bind<UfoSpawnPositionService>().AsSingle();
            Container.Bind<AsteroidSpawner>().AsSingle();
            Container.BindInterfacesAndSelfTo<UfoSpawner>().AsSingle();
            Container.Bind<EnemyWaveRespawnTimer>().AsSingle();
            Container.Bind<EnemyWaveProgressionService>().AsSingle();
            Container.Bind<EnemyWaveSpawnService>().AsSingle();
            Container.BindInterfacesTo<EnemyWaveLifecycleService>().AsSingle();
            Container.BindInterfacesAndSelfTo<ShipSpawner>().AsSingle();
            Container.Bind<IPlayerLivesService>().To<PlayerLivesService>().AsSingle();
            Container.BindInterfacesTo<ShipLivesLifecycleHandler>().AsSingle();
            Container.BindInterfacesTo<GameplayEntryService>().AsSingle();
            Container.BindInterfacesTo<ShipTelemetryPublisher>().AsSingle();
            Container.BindInterfacesTo<HudTelemetryUpdater>().AsSingle();
            Container.BindInterfacesTo<GameOverTelemetryUpdater>().AsSingle();
        }

        private void BindUiModels()
        {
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
        }

        private void DeclareGameplaySignals()
        {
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
