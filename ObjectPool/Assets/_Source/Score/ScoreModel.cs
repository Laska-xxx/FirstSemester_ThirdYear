using UnityEngine;

namespace Score
{
    public class ScoreModel
    {
        public int Score { get; private set; } = 0;
        public int PointsPerSecond { get; private set; }

        public ScoreModel(int pointsPerSecond)
        {
            PointsPerSecond = pointsPerSecond;
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public int GetScore()
        {
            return Score;
        }
    }
}