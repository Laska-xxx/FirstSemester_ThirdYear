using ResourceSystem.Data;
using ResourceSystem.Data.View;
using UnityEngine;

namespace ResourceSystem
{
    public class ResourceDataService
    {
        #region Singleton

        private static ResourceDataService _instance;

        public static ResourceDataService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new ResourceDataService();
                }
                return _instance;
            }
        }

        #endregion

        private const string _dataPath = "RecourceDataSO";
        private static ResourcesDataSO _resourcesData;

        public static void Init()
        {
            _resourcesData = Resources.Load(_dataPath) as ResourcesDataSO;
        }

        public bool TryGetActiveTime(ResourceType resourceType, out float duration)
        {
            duration = 0f;
            if (ResourceDataProvider
                .TryGetResourceData(resourceType, _resourcesData, out ResourceData resourcesData))
            {
                duration = resourcesData.EnrichTime;
                return true;
            }
            return false;
        }

        public bool TryGetDecayTime(ResourceType resourceType, out float duration)
        {
            duration = 0f;
            if (ResourceDataProvider.TryGetResourceData(resourceType, _resourcesData, out ResourceData resourcesData))
            {
                duration = resourcesData.DecayTime;
                return true;
            }
            return false;
        }
    }
}
