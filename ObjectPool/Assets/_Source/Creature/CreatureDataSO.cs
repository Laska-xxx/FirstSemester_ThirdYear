using UnityEngine;

namespace Creature
{
    [CreateAssetMenu(fileName = "CreatureDataSO", menuName = "SO/CreatureDataSO")]
    public class CreatureDataSO : ScriptableObject
    {
        [field: SerializeField] public int MaxHealth { get; private set; }
        [field: SerializeField] public int Damage { get; private set; }
        [field: SerializeField] public float JumpForce { get; private set; }
    }
}