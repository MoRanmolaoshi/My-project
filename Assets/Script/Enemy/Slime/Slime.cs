using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using MFarm.AStar;

namespace Mor.Enemy
{
    public class Slime : Enemy
    {
        protected override void Awake()
        {
            base.Awake();
            patrolState = new SlimePatrolState();
            chaseState = new SlimeChaseState();
            skillState = new SlimeSkillState();
            attackState = new SlimeAttackState();
        }
        protected override void Update()
        {
            base.Update();
            SlimeAnimator();
        }
        private void SlimeAnimator()
        {
            animator.SetBool("Idle", isIdle);
            animator.SetBool("Walk", isPatroling);
            animator.SetBool("Run",isChasing);
            if(isSkilling)
            {
                animator.SetTrigger("Run + Attack");
                isSkilling = false;
            }
        }

        // void OnTriggerEnter2D(Collider2D collision)
        // {
        //
        // }
        // private void Hurt(Transform attackerTransform)
        // {
        //     isHurt = true;
        //     currentAttacker = attackerTransform;
        //     //TurnToAttacker();
        //     rb.AddForce()
        //
        // }

        // private void TurnToAttacker()
        // {
        //     if (currentAttacker == null) return;
        //
        //     Vector2 direction = currentAttacker.position - transform.position;
        //
        //     // Snap to dominant axis (4-directional, same as Player)
        //     if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        //         direction.y = 0;
        //     else
        //         direction.x = 0;
        //
        //     direction.Normalize();
        //
        //     animator.SetFloat(InputX, direction.x);
        //     animator.SetFloat(InputY, direction.y);
        // }
    }
}
