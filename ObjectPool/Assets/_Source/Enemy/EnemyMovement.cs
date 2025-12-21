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

        IEnumerator MoveCorutine()
        {
            while (true)
            {
                _rb.AddForce(new Vector2(_rb.position.x * 1.5f, _rb.position.y * CreatureData.JumpForce));
                yield return new WaitForSeconds(2);
            }
        }

        private void OnDisable()
        {
            StopAllCoroutines();
        }
    }
}