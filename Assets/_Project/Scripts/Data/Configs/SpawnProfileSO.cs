using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [System.Serializable]
    public class SpawnWeightEntrySO
    {
        public MonsterConfigSO monsterConfig;
        [Min(1)] public int weight = 1;
    }

    [System.Serializable]
    public class SpawnSegmentSO
    {
        [Min(0f)] public float startTime;
        [Min(0f)] public float endTime = 30f;
        [Min(0f)] public float spawnPerSecond = 1f;
        public List<SpawnWeightEntrySO> entries = new();
    }

    [CreateAssetMenu(
        fileName = "SpawnProfile_",
        menuName = "ProjectSurvivor/Configs/Spawn Profile")]
    public class SpawnProfileSO : ScriptableObject
    {
        public string id;
        [Min(1)] public int durationSec = 180;
        public List<SpawnSegmentSO> segments = new();
    }
}
