using ProjectSurvivor.Core;
using UnityEngine;

namespace ProjectSurvivor.Systems
{
    public class LevelSystem : MonoBehaviour
    {
        [SerializeField] private int startLevel = 1;
        [SerializeField] private int startExp = 0;
        [SerializeField] private int expBase = 10;
        [SerializeField] private float expExponent = 1.2f;

        public int CurrentLevel { get; private set; }
        public int CurrentExp { get; private set; }
        public int RequiredExp => GetRequiredExp(CurrentLevel);

        private void Awake()
        {
            CurrentLevel = Mathf.Max(1, startLevel);
            CurrentExp = Mathf.Max(0, startExp);
            PublishExpChanged();
        }

        private void OnEnable()
        {
            EventBus.Instance.Subscribe<ExpCollectedEvent>(OnExpCollected);
        }

        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<ExpCollectedEvent>(OnExpCollected);
        }

        public void AddExp(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            CurrentExp += amount;
            TryLevelUpLoop();
            PublishExpChanged();
        }

        public int GetRequiredExp(int level)
        {
            var clampedLevel = Mathf.Max(1, level);
            var value = expBase * Mathf.Pow(clampedLevel, expExponent);
            return Mathf.Max(1, Mathf.FloorToInt(value));
        }

        private void TryLevelUpLoop()
        {
            while (CurrentExp >= RequiredExp)
            {
                var oldLevel = CurrentLevel;
                CurrentExp -= RequiredExp;
                CurrentLevel++;
                EventBus.Instance.Publish(new LevelUpEvent(oldLevel, CurrentLevel));
            }
        }

        private void OnExpCollected(ExpCollectedEvent evt)
        {
            AddExp(evt.Amount);
        }

        private void PublishExpChanged()
        {
            EventBus.Instance.Publish(new ExpChangedEvent(CurrentExp, RequiredExp, CurrentLevel));
        }

        private void OnValidate()
        {
            startLevel = Mathf.Max(1, startLevel);
            startExp = Mathf.Max(0, startExp);
            expBase = Mathf.Max(1, expBase);
            expExponent = Mathf.Max(1f, expExponent);
        }
    }
}
