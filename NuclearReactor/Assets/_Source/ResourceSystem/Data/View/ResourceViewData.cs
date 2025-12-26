using System;
using UnityEngine;

namespace ResourceSystem.Data.View
{
    [Serializable]
    public class ResourceViewData
    {
        [field: SerializeField] public ResourceType ResourceType { get; private set; }
        [field: SerializeField] public Sprite EnrichStateIcon { get; private set; }
        [field: SerializeField] public Sprite DecayStateIcon { get; private set; }
    }
}
