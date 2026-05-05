using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "LevelDatabase",
        menuName = "ProjectSurvivor/Configs/Level Database")]
    public class LevelDatabaseSO : ScriptableObject
    {
        public List<LevelConfigSO> levels = new();
    }
}
