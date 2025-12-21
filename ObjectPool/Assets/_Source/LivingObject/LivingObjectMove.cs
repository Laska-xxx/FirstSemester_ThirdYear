using Creature;
using UnityEngine;

namespace LivingObject
{
    public abstract class LivingObjectMove : MonoBehaviour, IMoveble
    {
        [field:SerializeField] public LivingObjectDataSO LivingObjectData {  get; private set; }
        protected Rigidbody2D _rb;

        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            Move();
        }

        public void Move()
        {
            _rb.linearVelocityX = LivingObjectData.Speed;
        }
    }
}