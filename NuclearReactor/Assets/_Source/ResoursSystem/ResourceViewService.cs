using ResoursSystem.Data;
using ResoursSystem.Data.View;
using UnityEngine;

namespace ResoursSystem
{
    public class ResourceViewService : MonoBehaviour
    {
        #region Singleton

        private static ResourceViewService instance;

        public static ResourceViewService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ResourceViewService();
                }
                return instance;
            }
        }

        #endregion

        private const string _dataPath = "RecourceViewDataSO";
        private readonly ResourcesViewDataSO _viewData;

        public ResourceViewService()
        {
            _viewData = Resources.Load(_dataPath) as ResourcesViewDataSO;
        }

        public bool TryGetActiveIcon(ResourceType resourceType ,out Sprite icon)
        {
            icon = null;
            if (ResourceDataProvider.TryGetResourceViewData(resourceType, _viewData, out ResourceViewData resourcesViewData))
            {
                icon = resourcesViewData.ActiveStateIcon;
                return true;
            }
            return false;
        }

        public bool TryGetDesayIcon(ResourceType resourceType, out Sprite icon)
        {
            icon = null;
            if (ResourceDataProvider.TryGetResourceViewData(resourceType, _viewData, out ResourceViewData resourcesViewData))
            {
                icon = resourcesViewData.DecayStateIcon;
                return true;
            }
            return false;
        }
    }
}