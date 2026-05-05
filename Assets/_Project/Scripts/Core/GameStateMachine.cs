using UnityEngine;

namespace ProjectSurvivor.Core
{
    public readonly struct GameStateChangedEvent
    {
        public GameStateChangedEvent(GameState previous, GameState next)
        {
            Previous = previous;
            Next = next;
        }

        public GameState Previous { get; }
        public GameState Next { get; }
    }

    public class GameStateMachine : MonoBehaviour
    {
        [SerializeField] private GameState currentState = GameState.Idle;

        public GameState CurrentState => currentState;

        public void EnterState(GameState next)
        {
            if (!CanTransition(currentState, next))
            {
                Debug.LogWarning($"Invalid transition: {currentState} -> {next}");
                return;
            }

            var previous = currentState;
            ExitState(previous);
            currentState = next;
            EventBus.Instance.Publish(new GameStateChangedEvent(previous, next));
        }

        public void ExitState(GameState state)
        {
            _ = state;
        }

        public bool CanTransition(GameState from, GameState to)
        {
            if (from == to)
            {
                return false;
            }

            if (from == GameState.Defeat || from == GameState.Victory)
            {
                return to == GameState.Idle;
            }

            return true;
        }
    }
}
