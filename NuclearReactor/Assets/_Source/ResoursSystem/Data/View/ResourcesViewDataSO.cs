using System.Collections.Generic;
using UnityEngine;

namespace ResoursSystem.Data.View
{
    [CreateAssetMenu(fileName = "RecourceViewDataSO", menuName = "SO/New Recource View Data")]
    public class ResourcesViewDataSO : ScriptableObject
    {
        [field: SerializeField] public List<ResourceViewData> RecourceViewData { get; private set; }
    }
}