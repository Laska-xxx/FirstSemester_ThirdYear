using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ui
{
    public class GameOverController : MonoBehaviour
    {
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button gameOverButton;

        private void Start()
        {
            gameOverButton.onClick.AddListener(GameOver);
        }

        public void ShowGameOver()
        {
            gameOverPanel.SetActive(true);
        }

        public void GameOver()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}