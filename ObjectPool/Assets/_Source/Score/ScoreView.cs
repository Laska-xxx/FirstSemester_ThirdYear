using TMPro;
using UnityEngine;

namespace Score
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        public void UpdateScore(int score)
        {
            scoreText.text = $"Score: {score}";
        }
    }
}