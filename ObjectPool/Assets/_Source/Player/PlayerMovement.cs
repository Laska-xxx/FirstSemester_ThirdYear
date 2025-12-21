using Creature;
using UnityEngine;

namespace Player
{
    public class PlayerMovement : CreatureMove
    {
        public override void Move()
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
            _rb.AddForce(Vector2.up * CreatureData.JumpForce, ForceMode2D.Impulse);
        }
    }
}