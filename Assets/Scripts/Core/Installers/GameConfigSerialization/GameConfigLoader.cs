using System;
using System.Collections.Generic;
using Asteroids.Data;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using UnityEngine;

namespace Asteroids.Core.Installers.GameConfigSerialization
{
    internal static class GameConfigLoader
    {
        private static readonly JsonSerializerSettings s_jsonSettings = CreateJsonSettings();

        /// <summary>
        /// Loads JSON from Resources across multiple frames and builds configs without loading gameplay prefabs.
        /// </summary>
        internal static async UniTask<LoadedGameConfigs> LoadDefinitionsWithoutGameplayPrefabsAsync()
        {
            await UniTask.Yield();
            ShipConfig ship = BuildShip(Deserialize<ShipConfigDto>(GameConfigResourcePaths.Ship));
            await UniTask.Yield();
            WeaponConfig weapon = BuildWeapon(Deserialize<WeaponConfigDto>(GameConfigResourcePaths.Weapon));
            await UniTask.Yield();
            AsteroidConfig asteroid = BuildAsteroid(Deserialize<AsteroidConfigDto>(GameConfigResourcePaths.Asteroid));
            await UniTask.Yield();
            UfoConfig ufo = BuildUfo(Deserialize<UfoConfigDto>(GameConfigResourcePaths.Ufo));
            await UniTask.Yield();
            EnemyWaveConfig enemyWave = BuildEnemyWave(Deserialize<EnemyWaveConfigDto>(GameConfigResourcePaths.EnemyWave));
            await UniTask.Yield();
            EnemyScoreConfig enemyScore = BuildEnemyScore(Deserialize<EnemyScoreConfigDto>(GameConfigResourcePaths.EnemyScore));

            return new LoadedGameConfigs(ship, weapon, asteroid, ufo, enemyWave, enemyScore);
        }

        private static JsonSerializerSettings CreateJsonSettings()
        {
            return new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Converters = { new StringEnumConverter() }
            };
        }

        private static T Deserialize<T>(string resourcePath)
        {
            string json = LoadJsonText(resourcePath);
            T dto = JsonConvert.DeserializeObject<T>(json, s_jsonSettings);
            if (dto == null)
            {
                throw new InvalidOperationException($"Game config JSON at '{resourcePath}' deserialized to null.");
            }

            return dto;
        }

        private static string LoadJsonText(string resourcePathWithoutExtension)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(resourcePathWithoutExtension);
            if (textAsset == null)
            {
                throw new InvalidOperationException(
                    $"Game config TextAsset not found. Expected Resources path '{resourcePathWithoutExtension}' (add a .json file under Assets/Resources).");
            }

            return textAsset.text;
        }

        private static ShipConfig BuildShip(ShipConfigDto dto)
        {
            return new ShipConfig(
                dto.ShipPrefabResourcePath,
                dto.ThrustEffectPrefabResourcePath,
                dto.SpawnPosition,
                dto.MotorAcceleration,
                dto.MaxMotorSpeed,
                dto.RotationSpeedDegreesPerSecond,
                dto.MaxHealth,
                dto.InitialLives,
                dto.RespawnInvulnerabilitySeconds);
        }

        private static WeaponConfig BuildWeapon(WeaponConfigDto dto)
        {
            return new WeaponConfig(
                dto.RocketPrefabResourcePath,
                dto.RocketSpeed,
                dto.RocketDamage,
                dto.RocketFireIntervalSeconds,
                dto.RocketMaxDistance,
                dto.RocketPoolSize,
                dto.LaserPrefabResourcePath,
                dto.LaserDamage,
                dto.LaserRechargeSeconds,
                dto.LaserPoolSize,
                dto.DamageLayerMask);
        }

        private static AsteroidConfig BuildAsteroid(AsteroidConfigDto dto)
        {
            return new AsteroidConfig(
                dto.AsteroidPrefabResourcePath,
                dto.AsteroidMiniPrefabResourcePath,
                dto.BigExplosionPrefabResourcePath,
                dto.MiniExplosionPrefabResourcePath,
                dto.AsteroidMiniPoolSize,
                dto.MaxHealth,
                dto.ContactDamage,
                dto.ContactDamageTargetLayerMask);
        }

        private static UfoConfig BuildUfo(UfoConfigDto dto)
        {
            return new UfoConfig(
                dto.UfoPrefabResourcePath,
                dto.RocketPrefabResourcePath,
                dto.PoolSize,
                dto.RocketPoolSize,
                dto.MaxHealth,
                dto.ContactDamage,
                dto.ContactDamageTargetLayerMask,
                dto.SpawnBandScale,
                dto.VerticalAmplitude,
                dto.VerticalFrequency,
                dto.RocketFireIntervalSeconds,
                dto.RocketSpeed,
                dto.RocketDamage,
                dto.RocketMaxDistance);
        }

        private static EnemyWaveConfig BuildEnemyWave(EnemyWaveConfigDto dto)
        {
            return new EnemyWaveConfig(
                dto.InitialAsteroidsPerWave,
                dto.InitialUfosPerWave,
                dto.BigAsteroidSpeed,
                dto.SmallAsteroidSpeed,
                dto.UfoSpeed,
                dto.SpeedIncreasePercent,
                dto.AsteroidCountIncrease,
                dto.UfoCountIncrease);
        }

        private static EnemyScoreConfig BuildEnemyScore(EnemyScoreConfigDto dto)
        {
            if (dto.Entries == null || dto.Entries.Count == 0)
            {
                throw new InvalidOperationException("Enemy score config must define a non-empty entries list.");
            }

            List<EnemyScoreEntry> entries = new List<EnemyScoreEntry>(dto.Entries.Count);

            for (int i = 0; i < dto.Entries.Count; i++)
            {
                EnemyScoreEntryDto row = dto.Entries[i];
                entries.Add(new EnemyScoreEntry
                {
                    ScoreType = row.ScoreType,
                    Points = row.Points
                });
            }

            return new EnemyScoreConfig(entries);
        }
    }
}
