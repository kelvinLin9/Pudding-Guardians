using System.Collections.Generic;
using ProjectSurvivor.Core;
using ProjectSurvivor.Data;
using ProjectSurvivor.Data.Configs;
using ProjectSurvivor.Gameplay;
using ProjectSurvivor.UI;
using UnityEngine;

namespace ProjectSurvivor.Systems
{
    public class CardSystem : MonoBehaviour
    {
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private LevelUpPanel levelUpPanel;
        [SerializeField] private CardDatabaseSO cardDatabase;
        [SerializeField] private bool fallbackToRuntimeDefaults = true;

        private readonly Dictionary<string, int> cardLevels = new();
        private readonly List<CardConfigSO> runtimeFallbackCards = new();

        private void Awake()
        {
            AutoWireReferences();
            EnsureRuntimeFallbackCards();
            ValidateReferences();
        }

        private void OnEnable()
        {
            EventBus.Instance.Subscribe<LevelUpEvent>(OnLevelUp);
        }

        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<LevelUpEvent>(OnLevelUp);
        }

        public List<CardConfigSO> DrawChoices(int count)
        {
            var sourceCards = GetSourceCards();
            var available = new List<CardConfigSO>();
            for (var i = 0; i < sourceCards.Count; i++)
            {
                var card = sourceCards[i];
                if (card == null || string.IsNullOrWhiteSpace(card.id))
                {
                    continue;
                }

                var level = GetCardLevel(card.id);
                if (level >= Mathf.Max(1, card.maxLevel))
                {
                    continue;
                }

                available.Add(card);
            }

            var choices = new List<CardConfigSO>();
            var take = Mathf.Min(count, available.Count);
            for (var i = 0; i < take; i++)
            {
                var index = Random.Range(0, available.Count);
                choices.Add(available[index]);
                available.RemoveAt(index);
            }

            return choices;
        }

        private void OnLevelUp(LevelUpEvent evt)
        {
            _ = evt;
            var choices = DrawChoices(3);
            EventBus.Instance.Publish(new CardChoicesGeneratedEvent(choices.Count));

            if (choices.Count == 0)
            {
                EventBus.Instance.Publish(new CardPickedEvent(string.Empty));
                return;
            }

            if (levelUpPanel == null)
            {
                Debug.LogError("CardSystem is missing LevelUpPanel reference.", this);
                return;
            }

            levelUpPanel.Show(choices, PickCard);
        }

        private void PickCard(string cardId)
        {
            var card = FindCard(cardId);
            if (card == null)
            {
                return;
            }

            var current = GetCardLevel(cardId);
            var maxLevel = Mathf.Max(1, card.maxLevel);
            if (current >= maxLevel)
            {
                return;
            }

            cardLevels[cardId] = current + 1;
            ApplyCardEffect(card);
            EventBus.Instance.Publish(new CardPickedEvent(cardId));
        }

        private void ApplyCardEffect(CardConfigSO card)
        {
            if (playerStats == null)
            {
                return;
            }

            var value = Mathf.Max(0f, card.valuePerLevel);
            switch (card.effectType)
            {
                case CardEffectType.AttackPowerPercent:
                    playerStats.IncreaseAttackPowerPercent(value);
                    break;
                case CardEffectType.AttackSpeedPercent:
                    playerStats.ReduceAttackIntervalPercent(value);
                    break;
                case CardEffectType.MoveSpeedPercent:
                    playerStats.IncreaseMoveSpeedPercent(value);
                    break;
                case CardEffectType.MaxHpAndHealFlat:
                    playerStats.IncreaseMaxHpAndHeal(value);
                    break;
                default:
                    Debug.LogWarning($"Unhandled card effect type: {card.effectType}", this);
                    break;
            }
        }

        private int GetCardLevel(string cardId)
        {
            if (cardLevels.TryGetValue(cardId, out var value))
            {
                return value;
            }

            return 0;
        }

        private CardConfigSO FindCard(string cardId)
        {
            var sourceCards = GetSourceCards();
            for (var i = 0; i < sourceCards.Count; i++)
            {
                if (sourceCards[i] != null && sourceCards[i].id == cardId)
                {
                    return sourceCards[i];
                }
            }

            return null;
        }

        private IReadOnlyList<CardConfigSO> GetSourceCards()
        {
            if (cardDatabase != null && cardDatabase.cards != null && cardDatabase.cards.Count > 0)
            {
                return cardDatabase.cards;
            }

            if (fallbackToRuntimeDefaults && runtimeFallbackCards.Count > 0)
            {
                return runtimeFallbackCards;
            }

            return System.Array.Empty<CardConfigSO>();
        }

        private void EnsureRuntimeFallbackCards()
        {
            if (!fallbackToRuntimeDefaults || runtimeFallbackCards.Count > 0)
            {
                return;
            }

            runtimeFallbackCards.Add(CreateRuntimeCard(
                "C001",
                "Power Core",
                "Attack Power +15%",
                CardEffectType.AttackPowerPercent,
                15f,
                5));
            runtimeFallbackCards.Add(CreateRuntimeCard(
                "C002",
                "Rapid Module",
                "Attack Speed +12%",
                CardEffectType.AttackSpeedPercent,
                12f,
                5));
            runtimeFallbackCards.Add(CreateRuntimeCard(
                "C003",
                "Mobility Boost",
                "Move Speed +8%",
                CardEffectType.MoveSpeedPercent,
                8f,
                5));
            runtimeFallbackCards.Add(CreateRuntimeCard(
                "C004",
                "Vital Upgrade",
                "Max HP +20 and Heal +20",
                CardEffectType.MaxHpAndHealFlat,
                20f,
                5));
        }

        private CardConfigSO CreateRuntimeCard(
            string id,
            string displayName,
            string description,
            CardEffectType effectType,
            float valuePerLevel,
            int maxLevel)
        {
            var card = ScriptableObject.CreateInstance<CardConfigSO>();
            card.id = id;
            card.displayName = displayName;
            card.description = description;
            card.effectType = effectType;
            card.valuePerLevel = valuePerLevel;
            card.maxLevel = maxLevel;
            return card;
        }

        private void OnDestroy()
        {
            for (var i = 0; i < runtimeFallbackCards.Count; i++)
            {
                if (runtimeFallbackCards[i] != null)
                {
                    Destroy(runtimeFallbackCards[i]);
                }
            }

            runtimeFallbackCards.Clear();
        }

        private void OnValidate()
        {
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (playerStats == null)
            {
                playerStats = FindFirstObjectByType<PlayerStats>();
            }

            if (levelUpPanel == null)
            {
                levelUpPanel = FindFirstObjectByType<LevelUpPanel>();
            }
        }

        private void ValidateReferences()
        {
            if (playerStats == null)
            {
                Debug.LogError("CardSystem is missing PlayerStats reference.", this);
            }

            if (levelUpPanel == null)
            {
                Debug.LogError("CardSystem is missing LevelUpPanel reference.", this);
            }

            if (cardDatabase == null && !fallbackToRuntimeDefaults)
            {
                Debug.LogError(
                    "CardSystem has no CardDatabase and runtime fallback is disabled.",
                    this);
            }
        }
    }
}
