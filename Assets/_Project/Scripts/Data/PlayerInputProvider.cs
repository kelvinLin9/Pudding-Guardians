using ProjectSurvivor.Gameplay;
using UnityEngine;

namespace ProjectSurvivor.Data
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerInputProvider : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;

        private void Awake()
        {
            AutoWireReferences();
            ValidateReferences();
        }

        private void Update()
        {
            var input = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical"));

            if (playerController == null)
            {
                return;
            }

            playerController.SetMoveInput(input);
        }

        private void OnValidate()
        {
            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (playerController == null)
            {
                playerController = GetComponent<PlayerController>();
            }
        }

        private void ValidateReferences()
        {
            if (playerController == null)
            {
                Debug.LogError("PlayerInputProvider is missing PlayerController reference.", this);
            }
        }
    }
}
