using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ResourceSystem
{
    public class ResourceView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image _image;
        private ResourceViewService _viewService = ResourceViewService.Instance;
        private Resource _resource;
        private Sprite _sprite;

        public void Init(Resource resource)
        {
            _resource = resource;
            nameText.text = _resource.ResourceType.ToString();
            UpdateView(true);
        }

        public void UpdateView(bool isDecay)
        {
            if (isDecay)
            {
                _viewService.TryGetEnrichIcon(_resource.ResourceType, out _sprite);
                _image.sprite = _sprite;
            }
            else
            {
                _viewService.TryGetDesayIcon(_resource.ResourceType, out _sprite);
                _image.sprite = _sprite;
            }
        }
    }
}