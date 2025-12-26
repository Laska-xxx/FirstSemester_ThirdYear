using System.Collections.Generic;
using UnityEngine;

namespace ResourceSystem.Data.View
{
    [CreateAssetMenu(fileName = "NewRecourceViewDataSO", menuName = "SO/RecourceViewData")]
    public class ResourcesViewDataSO : ScriptableObject
    {
        [field: SerializeField] public List<ResourceViewData> RecourceViewData { get; private set; }
    }
}