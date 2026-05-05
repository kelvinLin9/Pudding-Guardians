using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectSurvivor.UI
{
    public class CardOptionView : MonoBehaviour
    {
        [SerializeField] private Button selectButton;
        [SerializeField] private Text titleText;
        [SerializeField] private Text descriptionText;

        private string cardId;
        private Action<string> onSelect;

        private void Awake()
        {
            AutoWireReferences();
            if (selectButton != null)
            {
                selectButton.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (selectButton != null)
            {
                selectButton.onClick.RemoveListener(HandleClick);
            }
        }

        public void Bind(string id, string title, string description, Action<string> onSelectCallback)
        {
            cardId = id;
            onSelect = onSelectCallback;

            if (titleText != null)
            {
                titleText.text = title;
            }

            if (descriptionText != null)
            {
                descriptionText.text = description;
            }
        }

        private void HandleClick()
        {
            if (string.IsNullOrWhiteSpace(cardId))
            {
                return;
            }

            onSelect?.Invoke(cardId);
        }

        private void OnValidate()
        {
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (selectButton == null)
            {
                selectButton = GetComponent<Button>();
            }
        }
    }
}
