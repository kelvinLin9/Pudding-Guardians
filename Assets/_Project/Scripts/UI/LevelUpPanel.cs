using System;
using System.Collections.Generic;
using ProjectSurvivor.Data.Configs;
using UnityEngine;

namespace ProjectSurvivor.UI
{
    public class LevelUpPanel : MonoBehaviour
    {
        [SerializeField] private List<CardOptionView> optionViews = new();

        private Action<string> onCardSelected;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        public void Show(IReadOnlyList<CardConfigSO> cards, Action<string> onSelect)
        {
            onCardSelected = onSelect;
            gameObject.SetActive(true);

            for (var i = 0; i < optionViews.Count; i++)
            {
                var hasCard = i < cards.Count;
                optionViews[i].gameObject.SetActive(hasCard);
                if (!hasCard)
                {
                    continue;
                }

                var card = cards[i];
                optionViews[i].Bind(card.id, card.displayName, card.description, HandleCardSelected);
            }
        }

        public void Hide()
        {
            onCardSelected = null;
            gameObject.SetActive(false);
        }

        private void HandleCardSelected(string cardId)
        {
            onCardSelected?.Invoke(cardId);
            Hide();
        }
    }
}
