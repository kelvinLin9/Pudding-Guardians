using ProjectSurvivor.Data;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "CardConfig_",
        menuName = "ProjectSurvivor/Configs/Card Config")]
    public class CardConfigSO : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        public CardEffectType effectType;
        [Min(0f)] public float valuePerLevel = 10f;
        [Min(1)] public int maxLevel = 5;
    }
}
