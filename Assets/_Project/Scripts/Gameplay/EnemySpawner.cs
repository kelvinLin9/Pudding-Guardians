using System.Collections.Generic;
using ProjectSurvivor.Data.Configs;
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    [System.Serializable]
    public class SpawnWeightEntry
    {
        public EnemyController enemyPrefab;
        [Min(1)] public int weight = 1;
    }

    [System.Serializable]
    public class SpawnSegment
    {
        [Min(0f)] public float startTime;
        [Min(0f)] public float endTime = 30f;
        [Min(0f)] public float spawnPerSecond = 1f;
        public List<SpawnWeightEntry> entries = new();
    }

    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private Transform playerTarget;
        [SerializeField] private LevelConfigSO levelConfig;
        [SerializeField] private float spawnRadius = 10f;
        [SerializeField] private List<SpawnSegment> segments = new();

        private float elapsedTime;
        private float spawnBudget;

        private void Awake()
        {
            AutoWireReferences();
            ApplyLevelConfig(levelConfig);
            ValidateConfiguration();
        }

        private void Update()
        {
            TickSpawn(Time.deltaTime);
        }

        public void TickSpawn(float deltaTime)
        {
            elapsedTime += deltaTime;
            var segmentSo = GetActiveSegmentSO(elapsedTime);
            if (segmentSo != null)
            {
                spawnBudget += segmentSo.spawnPerSecond * deltaTime;
                while (spawnBudget >= 1f)
                {
                    spawnBudget -= 1f;
                    SpawnOne(segmentSo);
                }

                return;
            }

            var segment = GetActiveSegmentFallback(elapsedTime);
            if (segment == null)
            {
                return;
            }

            spawnBudget += segment.spawnPerSecond * deltaTime;
            while (spawnBudget >= 1f)
            {
                spawnBudget -= 1f;
                SpawnOne(segment);
            }
        }

        private SpawnSegmentSO GetActiveSegmentSO(float time)
        {
            if (levelConfig != null && levelConfig.spawnProfile != null)
            {
                var soSegments = levelConfig.spawnProfile.segments;
                for (var i = 0; i < soSegments.Count; i++)
                {
                    var segment = soSegments[i];
                    if (time >= segment.startTime && time < segment.endTime)
                    {
                        return segment;
                    }
                }
            }

            return null;
        }

        private SpawnSegment GetActiveSegmentFallback(float time)
        {
            for (var i = 0; i < segments.Count; i++)
            {
                var segment = segments[i];
                if (time >= segment.startTime && time < segment.endTime)
                {
                    return segment;
                }
            }

            return null;
        }

        private void SpawnOne(SpawnSegmentSO segment)
        {
            if (playerTarget == null)
            {
                return;
            }

            var monsterConfig = RollByWeight(segment.entries);
            if (monsterConfig == null || monsterConfig.enemyPrefab == null)
            {
                return;
            }

            var spawnPosition = GetSpawnPosition();
            var enemy = Instantiate(monsterConfig.enemyPrefab, spawnPosition, Quaternion.identity);
            enemy.ApplyConfig(monsterConfig);
            enemy.SetTarget(playerTarget);
        }

        private void SpawnOne(SpawnSegment segment)
        {
            if (playerTarget == null)
            {
                return;
            }

            var enemyPrefab = RollByWeight(segment.entries);
            if (enemyPrefab == null)
            {
                return;
            }

            var spawnPosition = GetSpawnPosition();
            var enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            enemy.SetTarget(playerTarget);
        }

        private Vector3 GetSpawnPosition()
        {
            var randomDirection = Random.insideUnitCircle.normalized;
            if (randomDirection.sqrMagnitude < 0.01f)
            {
                randomDirection = Vector2.up;
            }

            return playerTarget.position + (Vector3)(randomDirection * spawnRadius);
        }

        private EnemyController RollByWeight(List<SpawnWeightEntry> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return null;
            }

            var totalWeight = 0;
            for (var i = 0; i < entries.Count; i++)
            {
                if (entries[i].enemyPrefab == null)
                {
                    continue;
                }

                totalWeight += Mathf.Max(1, entries[i].weight);
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            var pick = Random.Range(0, totalWeight);
            var running = 0;
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.enemyPrefab == null)
                {
                    continue;
                }

                running += Mathf.Max(1, entry.weight);
                if (pick < running)
                {
                    return entry.enemyPrefab;
                }
            }

            return null;
        }

        private MonsterConfigSO RollByWeight(List<SpawnWeightEntrySO> entries)
        {
            if (entries == null || entries.Count == 0)
            {
                return null;
            }

            var totalWeight = 0;
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.monsterConfig == null || entry.monsterConfig.enemyPrefab == null)
                {
                    continue;
                }

                totalWeight += Mathf.Max(1, entry.weight);
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            var pick = Random.Range(0, totalWeight);
            var running = 0;
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (entry.monsterConfig == null || entry.monsterConfig.enemyPrefab == null)
                {
                    continue;
                }

                running += Mathf.Max(1, entry.weight);
                if (pick < running)
                {
                    return entry.monsterConfig;
                }
            }

            return null;
        }

        public void SetLevelConfig(LevelConfigSO config)
        {
            levelConfig = config;
            elapsedTime = 0f;
            spawnBudget = 0f;
        }

        private void ApplyLevelConfig(LevelConfigSO config)
        {
            if (config == null || config.spawnProfile == null)
            {
                return;
            }

            elapsedTime = 0f;
            spawnBudget = 0f;
        }

        private void OnValidate()
        {
            spawnRadius = Mathf.Max(1f, spawnRadius);
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (playerTarget != null)
            {
                return;
            }

            var player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                playerTarget = player.transform;
            }
        }

        private void ValidateConfiguration()
        {
            if (playerTarget == null)
            {
                Debug.LogError("EnemySpawner is missing player target reference.", this);
            }

            if (segments.Count == 0)
            {
                if (levelConfig == null || levelConfig.spawnProfile == null)
                {
                    Debug.LogError("EnemySpawner has no spawn profile or fallback segments.", this);
                }
                else if (levelConfig.spawnProfile.segments == null || levelConfig.spawnProfile.segments.Count == 0)
                {
                    Debug.LogError("EnemySpawner spawn profile has no segments.", this);
                }
            }
        }
    }
}
