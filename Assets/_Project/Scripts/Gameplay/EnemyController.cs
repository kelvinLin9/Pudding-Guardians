using UnityEngine;
using ProjectSurvivor.Data.Configs;

namespace ProjectSurvivor.Gameplay
{
    public readonly struct EnemyDiedEvent
    {
        public EnemyDiedEvent(EnemyController enemy)
        {
            Enemy = enemy;
        }

        public EnemyController Enemy { get; }
    }

    [RequireComponent(typeof(Collider2D))]
    public class EnemyController : MonoBehaviour, IDamageable
    {
        [Header("Base Stats")]
        [SerializeField] private float maxHp = 20f;
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float contactDamage = 8f;
        [SerializeField] private float contactDamageInterval = 0.25f;
        [SerializeField] private int expDrop = 2;
        [SerializeField] private ExperienceOrb expOrbPrefab;
        [SerializeField] private MonsterConfigSO monsterConfig;
        [SerializeField] private Transform target;

        private float currentHp;
        private float nextDamageAt;
        private bool isDead;

        private void Awake()
        {
            AutoWireReferences();
            ApplyConfig(monsterConfig);
            currentHp = Mathf.Max(1f, maxHp);
            if (expOrbPrefab == null)
            {
                Debug.LogWarning("EnemyController has no ExperienceOrb prefab set.", this);
            }
        }

        public void ApplyConfig(MonsterConfigSO config)
        {
            if (config == null)
            {
                return;
            }

            monsterConfig = config;
            maxHp = Mathf.Max(1f, config.maxHp);
            moveSpeed = Mathf.Max(0f, config.moveSpeed);
            contactDamage = Mathf.Max(0f, config.contactDamage);
            contactDamageInterval = Mathf.Max(0.05f, config.contactDamageInterval);
            expDrop = Mathf.Max(1, config.expDrop);
        }

        private void Update()
        {
            TickAI(Time.deltaTime);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void TickAI(float deltaTime)
        {
            if (target == null)
            {
                return;
            }

            var direction = (target.position - transform.position).normalized;
            transform.position += direction * (moveSpeed * deltaTime);
        }

        public void TakeDamage(float amount)
        {
            if (isDead)
            {
                return;
            }

            if (amount <= 0f)
            {
                return;
            }

            currentHp = Mathf.Max(0f, currentHp - amount);
            if (currentHp <= 0f)
            {
                Die();
            }
        }

        public void Die()
        {
            if (isDead)
            {
                return;
            }

            isDead = true;
            SpawnExpOrb();
            Core.EventBus.Instance.Publish(new EnemyDiedEvent(this));
            Destroy(gameObject);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (Time.time < nextDamageAt)
            {
                return;
            }

            var player = other.GetComponent<PlayerController>();
            if (player == null)
            {
                return;
            }

            nextDamageAt = Time.time + Mathf.Max(0.05f, contactDamageInterval);
            player.TakeDamage(contactDamage);
        }

        private void OnValidate()
        {
            ApplyConfig(monsterConfig);
            maxHp = Mathf.Max(1f, maxHp);
            moveSpeed = Mathf.Max(0f, moveSpeed);
            contactDamage = Mathf.Max(0f, contactDamage);
            contactDamageInterval = Mathf.Max(0.05f, contactDamageInterval);
            expDrop = Mathf.Max(1, expDrop);
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (target != null)
            {
                return;
            }

            var playerController = FindFirstObjectByType<PlayerController>();
            if (playerController != null)
            {
                target = playerController.transform;
            }
        }

        private void SpawnExpOrb()
        {
            if (expOrbPrefab == null)
            {
                return;
            }

            var orb = Instantiate(expOrbPrefab, transform.position, Quaternion.identity);
            orb.Initialize(expDrop);
        }
    }
}
