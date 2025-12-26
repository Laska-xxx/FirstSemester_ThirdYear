using ResourceSystem.Data;
using ResourceSystem.Data.View;
using UnityEngine;

namespace ResourceSystem
{
    public class ResourceDataProvider
    {
        public static bool TryGetResourceData(
            ResourceType resourceType, 
            ResourcesDataSO resourcesDataSO,
            out ResourceData resourcesData)
        {
            resourcesData = null;
            foreach (var item in resourcesDataSO.RecourceViewData)
            {
                if (item.ResourceType == resourceType)
                {
                    resourcesData = item;
                    return true;
                }
            }
            return false;
        }

        public static bool TryGetResourceViewData(
            ResourceType resourceType,
            ResourcesViewDataSO resourcesViewDataSO,
            out ResourceViewData resourcesViewData)
        {
            resourcesViewData = null;
            foreach (var item in resourcesViewDataSO.RecourceViewData)
            {
                if (item.ResourceType == resourceType)
                {
                    resourcesViewData = item;
                    return true;
                }
            }
            return false;
        }
    }
}