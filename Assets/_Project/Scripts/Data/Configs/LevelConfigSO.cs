using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "LevelConfig_",
        menuName = "ProjectSurvivor/Configs/Level Config")]
    public class LevelConfigSO : ScriptableObject
    {
        [Min(1)] public int levelId = 1;
        public string displayName = "Level 1";
        [Min(1f)] public float runDurationSeconds = 180f;
        public SpawnProfileSO spawnProfile;
        [Min(0)] public int unlockPrevLevelId;
    }
}
