using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    [RequireComponent(typeof(PlayerStats))]
    public class AutoAttackController : MonoBehaviour
    {
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private ProjectileController projectilePrefab;
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fallbackAttackInterval = 0.8f;
        [SerializeField] private float attackRange = 5f;

        private float attackTimer;

        private void Awake()
        {
            AutoWireReferences();
            ValidateReferences();
        }

        private void Update()
        {
            TickAttack(Time.deltaTime);
        }

        public void TickAttack(float deltaTime)
        {
            if (playerStats == null || playerStats.IsDead)
            {
                return;
            }

            var interval = playerStats.AttackInterval > 0f
                ? playerStats.AttackInterval
                : Mathf.Max(0.05f, fallbackAttackInterval);
            attackTimer += deltaTime;
            if (attackTimer < interval)
            {
                return;
            }

            var target = FindNearestTarget();
            if (target == null)
            {
                return;
            }

            attackTimer = 0f;
            FireAt(target);
        }

        public EnemyController FindNearestTarget()
        {
            var range = Mathf.Max(0.1f, attackRange);
            var hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);

            EnemyController nearest = null;
            var nearestDistance = float.MaxValue;
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<EnemyController>();
                if (enemy == null)
                {
                    continue;
                }

                var distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        public void FireAt(EnemyController target)
        {
            if (projectilePrefab == null)
            {
                return;
            }

            var spawnPoint = firePoint != null ? firePoint.position : transform.position;
            var projectile = Instantiate(projectilePrefab, spawnPoint, Quaternion.identity);
            projectile.Initialize(target.transform, transform, playerStats.AttackPower);
        }

        private void OnValidate()
        {
            fallbackAttackInterval = Mathf.Max(0.05f, fallbackAttackInterval);
            attackRange = Mathf.Max(0.1f, attackRange);
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (playerStats == null)
            {
                playerStats = GetComponent<PlayerStats>();
            }

            if (firePoint == null)
            {
                firePoint = transform;
            }
        }

        private void ValidateReferences()
        {
            if (playerStats == null)
            {
                Debug.LogError("AutoAttackController is missing PlayerStats reference.", this);
            }

            if (projectilePrefab == null)
            {
                Debug.LogError("AutoAttackController is missing Projectile prefab.", this);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, Mathf.Max(0.1f, attackRange));
        }
    }
}
