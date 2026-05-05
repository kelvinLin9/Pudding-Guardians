using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectSurvivor.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameStateMachine gameStateMachine;
        [SerializeField] private string lobbySceneName = "Lobby";

        private static GameBootstrap instance;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            AutoWireReferences();
            InitializeServices();
            LoadGlobalConfigs();
        }

        private void Start()
        {
            EnterLobby();
        }

        public void InitializeServices()
        {
            if (gameStateMachine == null)
            {
                Debug.LogError("GameBootstrap is missing GameStateMachine reference.");
            }
        }

        public void LoadGlobalConfigs()
        {
        }

        public void EnterLobby()
        {
            if (string.IsNullOrWhiteSpace(lobbySceneName))
            {
                Debug.LogError("Lobby scene name is empty.");
                return;
            }

            SceneManager.LoadScene(lobbySceneName);
            gameStateMachine?.EnterState(GameState.Idle);
        }

        private void AutoWireReferences()
        {
            if (gameStateMachine != null)
            {
                return;
            }

            gameStateMachine = GetComponent<GameStateMachine>();
            if (gameStateMachine == null)
            {
                gameStateMachine = FindFirstObjectByType<GameStateMachine>();
            }
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(lobbySceneName))
            {
                lobbySceneName = "Lobby";
            }

            AutoWireReferences();
        }
    }
}
