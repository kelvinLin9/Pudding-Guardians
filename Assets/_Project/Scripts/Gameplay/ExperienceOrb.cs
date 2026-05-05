using ProjectSurvivor.Core;
using ProjectSurvivor.Systems;
using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class ExperienceOrb : MonoBehaviour
    {
        [SerializeField] private int expValue = 1;

        private bool collected;

        public void Initialize(int value)
        {
            expValue = Mathf.Max(1, value);
            collected = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected)
            {
                return;
            }

            var player = other.GetComponent<PlayerController>();
            if (player == null)
            {
                return;
            }

            collected = true;
            EventBus.Instance.Publish(new ExpCollectedEvent(expValue));
            Destroy(gameObject);
        }

        private void OnValidate()
        {
            expValue = Mathf.Max(1, expValue);
        }
    }
}
