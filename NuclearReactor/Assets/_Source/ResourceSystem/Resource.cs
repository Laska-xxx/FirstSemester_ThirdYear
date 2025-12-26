using ResourceSystem.Data;
using System.Diagnostics;

namespace ResourceSystem
{
    public class Resource
	{
		public readonly float EnrichTime;
		public readonly float DecayTime;
        public readonly ResourceType ResourceType;

        public Resource(ResourceType resourceType)
        {
            ResourceType = resourceType;
            bool successForActiveTime = ResourceDataService.Instance.TryGetActiveTime(ResourceType, out EnrichTime);
            bool successForDecayTime = ResourceDataService.Instance.TryGetDecayTime(ResourceType, out DecayTime);
        }
    }
}
