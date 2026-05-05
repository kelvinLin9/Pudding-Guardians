using ProjectSurvivor.Gameplay;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "MonsterConfig_",
        menuName = "ProjectSurvivor/Configs/Monster Config")]
    public class MonsterConfigSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public EnemyController enemyPrefab;
        [Min(1f)] public float maxHp = 20f;
        [Min(0f)] public float moveSpeed = 3f;
        [Min(0f)] public float contactDamage = 8f;
        [Min(0.05f)] public float contactDamageInterval = 0.25f;
        [Min(1)] public int expDrop = 2;
    }
}
