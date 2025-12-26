using UnityEngine;
using ResourceSystem;
using UnityEngine.UI;
using System.Collections;
using Core;

namespace Ui
{
    public class ResourceButton : MonoBehaviour
    {
        [SerializeField] private ResourceView view;
        private ResourceDataService _dataService = ResourceDataService.Instance;
        private Button _button;
        private float _decayTime;
        private float _activeTime;

        public void Init(Resource resource)
        {
            _button = GetComponent<Button>();
            _activeTime = resource.EnrichTime;
            _decayTime = resource.DecayTime;

            _button.onClick.AddListener(StopDecay);

            view.Init(resource);
            StartCoroutine(DecayTimer());
        }

        private IEnumerator DecayTimer()
        {
            view.UpdateView(true);
            _button.interactable = true;
            yield return new WaitForSeconds(_decayTime);
            Game.Instance.GameOver();
        }

        private IEnumerator EnrichTimer()
        {
            view.UpdateView(false);
            _button.interactable = false;
            yield return new WaitForSeconds(_activeTime);
            StartCoroutine(DecayTimer());
        }

        private void StopDecay()
        {
            StopAllCoroutines();
            StartCoroutine(EnrichTimer());
        }
    }

}