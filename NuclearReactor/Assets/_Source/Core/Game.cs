using Ui;
using UnityEngine;

namespace Core
{
    public class Game : MonoBehaviour
    {
        public static Game Instance { get; private set; }

        private TimerController _timer;
        private GameOverController _gameOver;

        public void Init(TimerController timer, GameOverController gameOver)
        {
            if (Instance != null)
                return;

            Instance = this;

            _timer = timer;
            _gameOver = gameOver;
            Time.timeScale = 1;

            _timer.Init();
        }

        public void GameOver()
        {
            Time.timeScale = 0;
            _timer.StopAllCoroutines();
            _gameOver.ShowGameOver();
        }
    }
}
