using System.Collections;
using UnityEngine;

namespace Score
{
    public class ScoreController : MonoBehaviour 
    {
        private ScoreModel _scoreModel;
        private ScoreView _scoreView;

        public void Init(ScoreModel scoreModel, ScoreView scoreView)
        {
            _scoreModel = scoreModel;
            _scoreView = scoreView;
            StartCoroutine(ScoreCountine());
        }


        public IEnumerator ScoreCountine()
        {
            while (true)
            {
                yield return new WaitForSeconds(1);
                _scoreModel.AddScore(_scoreModel.PointsPerSecond);
                _scoreView.UpdateScore(_scoreModel.GetScore());
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }
    }
}