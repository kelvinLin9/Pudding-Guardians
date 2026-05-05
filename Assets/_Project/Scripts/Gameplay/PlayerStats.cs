using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    public readonly struct PlayerDiedEvent
    {
    }

    public readonly struct PlayerHealthChangedEvent
    {
        public PlayerHealthChangedEvent(float currentHp, float maxHp)
        {
            CurrentHp = currentHp;
            MaxHp = maxHp;
        }

        public float CurrentHp { get; }
        public float MaxHp { get; }
    }

    public class PlayerStats : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float moveSpeed = 4.5f;
        [SerializeField] private float attackPower = 10f;
        [SerializeField] private float attackInterval = 0.8f;

        public float MaxHp => maxHp;
        public float CurrentHp { get; private set; }
        public float MoveSpeed => moveSpeed;
        public float AttackPower => attackPower;
        public float AttackInterval => attackInterval;
        public bool IsDead { get; private set; }

        private void Awake()
        {
            Initialize(maxHp, moveSpeed);
        }

        public void Initialize(float initialMaxHp, float initialMoveSpeed)
        {
            maxHp = Mathf.Max(1f, initialMaxHp);
            moveSpeed = Mathf.Max(0f, initialMoveSpeed);
            CurrentHp = maxHp;
            IsDead = false;
            PublishHealthChanged();
        }

        public void SetMoveSpeed(float value)
        {
            moveSpeed = Mathf.Max(0f, value);
        }

        public void IncreaseMoveSpeedPercent(float percent)
        {
            var ratio = Mathf.Max(0f, percent) / 100f;
            moveSpeed = Mathf.Max(0f, moveSpeed * (1f + ratio));
        }

        public void IncreaseAttackPowerPercent(float percent)
        {
            var ratio = Mathf.Max(0f, percent) / 100f;
            attackPower = Mathf.Max(0f, attackPower * (1f + ratio));
        }

        public void ReduceAttackIntervalPercent(float percent)
        {
            var ratio = Mathf.Clamp01(Mathf.Max(0f, percent) / 100f);
            attackInterval = Mathf.Max(0.05f, attackInterval * (1f - ratio));
        }

        public void IncreaseMaxHpAndHeal(float amount)
        {
            var value = Mathf.Max(0f, amount);
            maxHp += value;
            CurrentHp = Mathf.Min(maxHp, CurrentHp + value);
            PublishHealthChanged();
        }

        public void TakeDamage(float amount)
        {
            if (IsDead)
            {
                return;
            }

            if (amount <= 0f)
            {
                return;
            }

            CurrentHp = Mathf.Max(0f, CurrentHp - amount);
            PublishHealthChanged();

            if (CurrentHp <= 0f)
            {
                IsDead = true;
                Core.EventBus.Instance.Publish(new PlayerDiedEvent());
            }
        }

        public void Heal(float amount)
        {
            if (IsDead)
            {
                return;
            }

            if (amount <= 0f)
            {
                return;
            }

            CurrentHp = Mathf.Min(maxHp, CurrentHp + amount);
            PublishHealthChanged();
        }

        private void PublishHealthChanged()
        {
            Core.EventBus.Instance.Publish(new PlayerHealthChangedEvent(CurrentHp, maxHp));
        }

        private void OnValidate()
        {
            maxHp = Mathf.Max(1f, maxHp);
            moveSpeed = Mathf.Max(0f, moveSpeed);
            attackPower = Mathf.Max(0f, attackPower);
            attackInterval = Mathf.Max(0.05f, attackInterval);
        }
    }
}
