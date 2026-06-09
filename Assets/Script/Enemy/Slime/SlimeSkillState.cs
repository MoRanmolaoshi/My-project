using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mor.Enemy
{
    public class SlimeSkillState : BaseState
    {
        private bool wasSkilled;
        private Transform player;
        private Vector3 targetPos;       // 等待期间持续更新，最后一帧锁定为目标
        private float skillTimer = 0.5f; // 技能释放后等待时间
        private float WaitTime = 0.5f; // 等待时间
        private bool canAttacked;
        public override void EnterState(Enemy enemy)
        {
            canAttacked = false;
            currentEnemy = enemy;
            currentEnemy.isSkilling = true;
            currentEnemy.isChasing = false;
            currentEnemy.isWaiting = false;
            wasSkilled = false;
            player = GameObject.FindGameObjectWithTag("Player").transform;

        }

        public override void LogicUpdate()
        {
            //技能结束
            if(wasSkilled)
            {
                skillTimer -= Time.deltaTime;
                if(skillTimer <= 0f)
                {
                    skillTimer = 0.5f;
                    //判断玩家是否在攻击范围内
                    if(currentEnemy.CanAttackPlayer(currentEnemy.transform, player, currentEnemy.AttackRange))
                    {
                        currentEnemy.SwitchState(EnemyState.attackState);
                    }
                    else if(currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
                    {
                        currentEnemy.SwitchState(EnemyState.chaseState);
                    }
                    else
                    {
                        currentEnemy.SwitchState(EnemyState.patrolState);
                    }
                }
            }
        }

        public override void PhysicsUpdate()
        {
             if (!canAttacked)
             {
                WaitTime -= Time.deltaTime;
                // 等待期间持续追踪Player位置
                if (player != null)
                    targetPos = player.position;

                if (WaitTime <= 0f)
                {
                    canAttacked = true;
                    WaitTime = 0.5f; // 重置等待时间
                    currentEnemy.StartCoroutine(RunAndAttack());
                }
             }
        }
        private IEnumerator RunAndAttack()
        {
            canAttacked = false;

            // 设为Kinematic并清零速度，彻底切断物理系统对位置的干预
            RigidbodyType2D originalType = currentEnemy.rb.bodyType;
            currentEnemy.rb.bodyType = RigidbodyType2D.Kinematic;
            currentEnemy.rb.velocity = Vector2.zero;

            // 禁用Animator Root Motion，防止动画覆盖位置
            Animator anim = currentEnemy.GetComponent<Animator>();
            bool originalRootMotion = anim != null ? anim.applyRootMotion : false;
            if (anim != null)
                anim.applyRootMotion = false;

            Vector3 startPos = currentEnemy.transform.position;

            // 面朝目标方向
            Vector3 direction = (targetPos - startPos).normalized;
            if (Mathf.Abs(direction.x) > 0.01f)
            {
                Vector3 scale = currentEnemy.transform.localScale;
                scale.x = direction.x > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
                currentEnemy.transform.localScale = scale;
            }

            float totalTime = 1f;
            float jumpHeight = 1f;
            float riseEnd = 0.3f;
            float fallStart = 0.6f;
            float peakY = targetPos.y + jumpHeight;
            float elapsed = 0f;
            int frameCount = 0;

            while (elapsed < totalTime)
            {
                elapsed += Time.deltaTime;
                frameCount++;
                float xT = Mathf.Clamp01(elapsed / totalTime);
                float newX = Mathf.Lerp(startPos.x, targetPos.x, xT);
                float newY;

                if (elapsed <= riseEnd)
                {
                    float yT = Mathf.Clamp01(elapsed / riseEnd);
                    newY = Mathf.Lerp(startPos.y, peakY, yT);
                }
                else if (elapsed <= fallStart)
                {
                    newY = peakY;
                }
                else
                {
                    float yT = Mathf.Clamp01((elapsed - fallStart) / (totalTime - fallStart));
                    newY = Mathf.Lerp(peakY, targetPos.y, yT);
                    // Debug.Log($"[下落阶段 第{frameCount}帧] pos=({newX:F3}, {newY:F3}) targetY={targetPos.y:F3} yT={yT:F3} elapsed={elapsed:F3}");
                }

                currentEnemy.transform.position = new Vector3(newX, newY, currentEnemy.transform.position.z);
                yield return null;
            }

            currentEnemy.transform.position = new Vector3(targetPos.x, targetPos.y, currentEnemy.transform.position.z);

            // 恢复原始bodyType和Root Motion
            currentEnemy.rb.bodyType = originalType;
            if (anim != null)
                anim.applyRootMotion = originalRootMotion;
            wasSkilled = true;
        }
        public override void ExitState()
        {
            // 退出状态时确保Rigidbody2D恢复为Dynamic
            if (currentEnemy != null && currentEnemy.rb != null)
                currentEnemy.rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }
}
