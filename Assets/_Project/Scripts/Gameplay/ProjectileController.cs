using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    [RequireComponent(typeof(Collider2D))]
    public class ProjectileController : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float lifeSeconds = 2f;

        private Transform target;
        private Transform owner;
        private float damage;
        private float aliveTime;
        private bool hasHit;

        public void Initialize(Transform targetTransform, Transform ownerTransform, float attackDamage)
        {
            target = targetTransform;
            owner = ownerTransform;
            damage = Mathf.Max(0f, attackDamage);
            aliveTime = 0f;
            hasHit = false;
        }

        private void Update()
        {
            TickMove(Time.deltaTime);
        }

        public void TickMove(float deltaTime)
        {
            if (hasHit)
            {
                return;
            }

            aliveTime += deltaTime;
            if (aliveTime >= lifeSeconds)
            {
                Despawn();
                return;
            }

            if (target == null)
            {
                Despawn();
                return;
            }

            var direction = (target.position - transform.position).normalized;
            transform.position += direction * (speed * deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit)
            {
                return;
            }

            if (owner != null && other.transform == owner)
            {
                return;
            }

            var damageable = other.GetComponent<IDamageable>();
            if (damageable == null)
            {
                return;
            }

            hasHit = true;
            damageable.TakeDamage(damage);
            Despawn();
        }

        private void OnValidate()
        {
            speed = Mathf.Max(0.1f, speed);
            lifeSeconds = Mathf.Max(0.1f, lifeSeconds);
        }

        private void Despawn()
        {
            Destroy(gameObject);
        }
    }
}
