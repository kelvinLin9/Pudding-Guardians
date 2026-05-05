using ProjectSurvivor.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectSurvivor.UI
{
    public class ResultPanel : MonoBehaviour
    {
        [SerializeField] private Text titleText;
        [SerializeField] private Text levelText;
        [SerializeField] private Text killText;
        [SerializeField] private Text survivalText;
        [SerializeField] private string battleSceneName = "Battle";
        [SerializeField] private string lobbySceneName = "Lobby";

        private void Start()
        {
            Render();
        }

        public void Render()
        {
            if (!RunResultRuntime.HasResult)
            {
                if (titleText != null)
                {
                    titleText.text = "No Result";
                }

                return;
            }

            var result = RunResultRuntime.Current;
            if (titleText != null)
            {
                titleText.text = result.IsVictory ? "Victory" : "Defeat";
            }

            if (levelText != null)
            {
                levelText.text = $"Level: {result.LevelId}";
            }

            if (killText != null)
            {
                killText.text = $"Kills: {result.KillCount}";
            }

            if (survivalText != null)
            {
                survivalText.text = $"Survival: {result.SurvivalSeconds:0.0}s";
            }
        }

        public void OnClickRetry()
        {
            if (string.IsNullOrWhiteSpace(battleSceneName))
            {
                Debug.LogError("ResultPanel battle scene name is empty.", this);
                return;
            }

            SceneManager.LoadScene(battleSceneName);
        }

        public void OnClickBackToLobby()
        {
            if (string.IsNullOrWhiteSpace(lobbySceneName))
            {
                Debug.LogError("ResultPanel lobby scene name is empty.", this);
                return;
            }

            SceneManager.LoadScene(lobbySceneName);
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(battleSceneName))
            {
                battleSceneName = "Battle";
            }

            if (string.IsNullOrWhiteSpace(lobbySceneName))
            {
                lobbySceneName = "Lobby";
            }
        }
    }
}
