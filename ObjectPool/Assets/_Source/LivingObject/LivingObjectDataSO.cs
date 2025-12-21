using UnityEngine;

namespace LivingObject
{
    [CreateAssetMenu(fileName = "LivingObjectDataSO", menuName = "SO/LivingObjectDataSO")]
    public class LivingObjectDataSO : ScriptableObject
    {
        [field: SerializeField] public int Damage { get; private set; }
        [field: SerializeField] public float Speed { get; private set; }
    }
}