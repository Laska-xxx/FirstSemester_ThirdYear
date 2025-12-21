using Player;
using UnityEngine;

namespace HitIfCollision
{
    public class DeadLine : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<PlayerHealth>(out var player))
                player.GetDamage(damage);
        }
    }
}