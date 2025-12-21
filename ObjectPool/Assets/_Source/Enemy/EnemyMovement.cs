using Creature;
using System.Collections;
using UnityEngine;

namespace Enemy
{
    public class EnemyMovement : CreatureMove
    {
        public override void Move()
        {
            StartCoroutine(MoveCorutine());
        }

        public void StopMove()
        {
            StopCoroutine(MoveCorutine());
        }

        private IEnumerator MoveCorutine()
        {
            while (true)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
                _rb.AddForce(Vector2.up * CreatureData.JumpForce, ForceMode2D.Impulse);
                _rb.AddForce(Vector2.left * 3, ForceMode2D.Impulse);
                yield return new WaitForSeconds(1f);
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }
    }
}