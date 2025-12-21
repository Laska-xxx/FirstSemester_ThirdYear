using Creature;

namespace Enemy
{
    public class EnemyHealth : CreatureHealth
    {
        private EnemyBase _enemy;

        private void Start()
        {
            _curHealth = creatureData.MaxHealth;
            TryGetComponent<EnemyBase>(out _enemy);
        }

        public override void Die()
        {
            _enemy.End();
        }

        
    }

}