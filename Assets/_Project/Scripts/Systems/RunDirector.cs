using ProjectSurvivor.Core;
using ProjectSurvivor.Data.Configs;
using ProjectSurvivor.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectSurvivor.Systems
{
    public class RunDirector : MonoBehaviour
    {
        [SerializeField] private GameStateMachine gameStateMachine;
        [SerializeField] private EnemySpawner enemySpawner;
        [SerializeField] private LevelConfigSO levelConfig;
        [SerializeField] private float runDurationSeconds = 180f;
        [SerializeField] private int levelId = 1;
        [SerializeField] private string resultSceneName = "Result";

        private float remainingSeconds;
        private bool runStarted;
        private bool isRunEnded;

        public float RemainingSeconds => remainingSeconds;

        private void Awake()
        {
            AutoWireReferences();
            ValidateReferences();
        }

        private void OnEnable()
        {
            EventBus.Instance.Subscribe<PlayerDiedEvent>(OnPlayerDied);
            EventBus.Instance.Subscribe<EnemyDiedEvent>(OnEnemyDied);
            EventBus.Instance.Subscribe<CardChoicesGeneratedEvent>(OnCardChoicesGenerated);
            EventBus.Instance.Subscribe<CardPickedEvent>(OnCardPicked);
        }

        private void OnDisable()
        {
            EventBus.Instance.Unsubscribe<PlayerDiedEvent>(OnPlayerDied);
            EventBus.Instance.Unsubscribe<EnemyDiedEvent>(OnEnemyDied);
            EventBus.Instance.Unsubscribe<CardChoicesGeneratedEvent>(OnCardChoicesGenerated);
            EventBus.Instance.Unsubscribe<CardPickedEvent>(OnCardPicked);
            Time.timeScale = 1f;
        }

        private void Start()
        {
            StartRun();
        }

        private void Update()
        {
            if (!runStarted || isRunEnded)
            {
                return;
            }

            if (gameStateMachine != null && gameStateMachine.CurrentState != GameState.InBattle)
            {
                return;
            }

            remainingSeconds -= Time.deltaTime;
            if (remainingSeconds <= 0f)
            {
                remainingSeconds = 0f;
                EndRun(true);
            }
        }

        public void StartRun()
        {
            RunResultRuntime.Clear();
            KillCounter.Reset();
            Time.timeScale = 1f;
            ApplyLevelConfig();
            remainingSeconds = Mathf.Max(1f, runDurationSeconds);
            runStarted = true;
            isRunEnded = false;
            gameStateMachine?.EnterState(GameState.InBattle);
            EventBus.Instance.Publish(new RunStartedEvent(levelId));
        }

        public void EndRun(bool isVictory)
        {
            if (isRunEnded)
            {
                return;
            }

            isRunEnded = true;
            runStarted = false;
            Time.timeScale = 1f;

            var result = new RunResultData
            {
                IsVictory = isVictory,
                LevelId = levelId,
                KillCount = KillCounter.Current,
                SurvivalSeconds = Mathf.Max(0f, runDurationSeconds - remainingSeconds)
            };

            RunResultRuntime.Set(result);
            EventBus.Instance.Publish(new RunEndedEvent(result));
            gameStateMachine?.EnterState(isVictory ? GameState.Victory : GameState.Defeat);

            if (string.IsNullOrWhiteSpace(resultSceneName))
            {
                Debug.LogError("RunDirector result scene name is empty.", this);
                return;
            }

            SceneManager.LoadScene(resultSceneName);
        }

        private void OnPlayerDied(PlayerDiedEvent evt)
        {
            _ = evt;
            EndRun(false);
        }

        private void OnEnemyDied(EnemyDiedEvent evt)
        {
            _ = evt;
            KillCounter.Increase();
        }

        private void OnCardChoicesGenerated(CardChoicesGeneratedEvent evt)
        {
            _ = evt;
            if (isRunEnded)
            {
                return;
            }

            if (evt.Count <= 0)
            {
                return;
            }

            gameStateMachine?.EnterState(GameState.LevelUpPause);
            Time.timeScale = 0f;
        }

        private void OnCardPicked(CardPickedEvent evt)
        {
            _ = evt;
            if (isRunEnded)
            {
                return;
            }

            if (gameStateMachine != null && gameStateMachine.CurrentState != GameState.LevelUpPause)
            {
                return;
            }

            Time.timeScale = 1f;
            gameStateMachine?.EnterState(GameState.InBattle);
        }

        private void OnValidate()
        {
            runDurationSeconds = Mathf.Max(1f, runDurationSeconds);
            if (string.IsNullOrWhiteSpace(resultSceneName))
            {
                resultSceneName = "Result";
            }

            if (levelConfig != null)
            {
                levelId = Mathf.Max(1, levelConfig.levelId);
                runDurationSeconds = Mathf.Max(1f, levelConfig.runDurationSeconds);
            }

            AutoWireReferences();
        }

        private void AutoWireReferences()
        {
            if (gameStateMachine == null)
            {
                gameStateMachine = FindFirstObjectByType<GameStateMachine>();
            }

            if (enemySpawner == null)
            {
                enemySpawner = FindFirstObjectByType<EnemySpawner>();
            }
        }

        private void ValidateReferences()
        {
            if (gameStateMachine == null)
            {
                Debug.LogError("RunDirector is missing GameStateMachine reference.", this);
            }

            if (levelConfig != null && enemySpawner == null)
            {
                Debug.LogError(
                    "RunDirector has LevelConfig but no EnemySpawner reference.",
                    this);
            }
        }

        private void ApplyLevelConfig()
        {
            if (levelConfig == null)
            {
                return;
            }

            levelId = Mathf.Max(1, levelConfig.levelId);
            runDurationSeconds = Mathf.Max(1f, levelConfig.runDurationSeconds);
            enemySpawner?.SetLevelConfig(levelConfig);
        }
    }

    public static class KillCounter
    {
        public static int Current { get; private set; }

        public static void Reset()
        {
            Current = 0;
        }

        public static void Increase()
        {
            Current++;
        }
    }
}
