using System.Collections;
using TMPro;
using UnityEngine;

namespace Ui
{
    public class TimerController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;
        private float _timer = 0;

        public void Init()
        {
            StartCoroutine(Timer());
        }

        private IEnumerator Timer()
        {
            while (true)
            {
                _timer += 0.1f;
                int minutes = Mathf.FloorToInt(_timer / 60f);
                int seconds = Mathf.FloorToInt(_timer % 60f);
                timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
}