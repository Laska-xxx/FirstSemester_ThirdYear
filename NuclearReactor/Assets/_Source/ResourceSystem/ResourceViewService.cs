using ResourceSystem.Data;
using ResourceSystem.Data.View;
using UnityEngine;

namespace ResourceSystem
{
    public class ResourceViewService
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
        private static ResourcesViewDataSO _viewData;

        public static void Init()
        {
            _viewData = Resources.Load(_dataPath) as ResourcesViewDataSO;
        }

        public bool TryGetEnrichIcon(ResourceType resourceType ,out Sprite icon)
        {
            icon = null;
            if (ResourceDataProvider.TryGetResourceViewData(resourceType, _viewData, out ResourceViewData resourcesViewData))
            {
                icon = resourcesViewData.EnrichStateIcon;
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