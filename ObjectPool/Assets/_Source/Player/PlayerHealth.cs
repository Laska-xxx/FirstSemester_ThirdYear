using Creature;
using UnityEngine.SceneManagement;

namespace Player
{
    public class PlayerHealth : CreatureHealth
    {
        private ViewPlayerHealth _viewPlayerHealth;
        private PlayerMovement _playerMove;
        public void Init(ViewPlayerHealth view)
        {
            _playerMove = GetComponent<PlayerMovement>();
            _curHealth = creatureData.MaxHealth;
            _viewPlayerHealth = view;
            _viewPlayerHealth.SpawnHealthPont(_curHealth);
        }
        public override void GetDamage(int damage)
        {
            base.GetDamage(damage);
            _viewPlayerHealth.UpdateHealth(damage);
            _playerMove?.Move();

        }
        public override void Die()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}