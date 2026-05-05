using UnityEngine;

namespace ProjectSurvivor.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerStats playerStats;

        private Vector2 moveInput;

        private void Awake()
        {
            AutoWireReferences();
            ValidateReferences();
        }

        private void FixedUpdate()
        {
            TickMovement(Time.fixedDeltaTime);
        }

        public void SetMoveInput(Vector2 input)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
        }

        public void TickMovement(float deltaTime)
        {
            _ = deltaTime;
            if (playerStats.IsDead)
            {
                rb.velocity = Vector2.zero;
                return;
            }

            rb.velocity = moveInput * playerStats.MoveSpeed;
        }

        public void TakeDamage(float amount)
        {
            playerStats.TakeDamage(amount);
        }

        private void OnValidate()
        {
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (rb == null)
            {
                rb = GetComponent<Rigidbody2D>();
            }

            if (playerStats == null)
            {
                playerStats = GetComponent<PlayerStats>();
            }
        }

        private void ValidateReferences()
        {
            if (rb == null)
            {
                Debug.LogError("PlayerController is missing Rigidbody2D reference.", this);
            }

            if (playerStats == null)
            {
                Debug.LogError("PlayerController is missing PlayerStats reference.", this);
            }
        }
    }
}
