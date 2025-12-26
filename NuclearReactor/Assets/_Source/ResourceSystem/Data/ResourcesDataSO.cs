using System.Collections.Generic;
using UnityEngine;

namespace ResourceSystem.Data
{
    [CreateAssetMenu(fileName = "RecourceDataSO", menuName = "SO/New Recource Data")]
    public class ResourcesDataSO : ScriptableObject
    {
        [field: SerializeField] public List<ResourceData> RecourceViewData { get; private set; }
    }
}