using UnityEngine;

namespace Creature
{
    public abstract class CreatureMove : MonoBehaviour, IMoveble
    {
        [field: SerializeField] public CreatureDataSO CreatureData {  get; private set; }
        protected Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public abstract void Move();
    }
}