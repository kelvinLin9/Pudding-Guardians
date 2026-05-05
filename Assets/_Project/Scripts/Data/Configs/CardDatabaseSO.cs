using System.Collections.Generic;
using UnityEngine;

namespace ProjectSurvivor.Data.Configs
{
    [CreateAssetMenu(
        fileName = "CardDatabase",
        menuName = "ProjectSurvivor/Configs/Card Database")]
    public class CardDatabaseSO : ScriptableObject
    {
        public List<CardConfigSO> cards = new();
    }
}
