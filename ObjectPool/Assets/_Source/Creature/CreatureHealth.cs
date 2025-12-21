using UnityEngine;

namespace Creature
{
    public abstract class CreatureHealth : MonoBehaviour, IDamageble
    {
        [SerializeField] protected CreatureDataSO creatureData;
        protected int _curHealth;

        public virtual void GetDamage(int damage)
        {
            _curHealth -= damage;
            if (_curHealth <= 0)
            {
                Die();
            }
        }
        public abstract void Die();
    }
}