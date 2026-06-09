using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mor.Enemy
{
    public class SlimeAttackState : BaseState
    {
        private static readonly int AttackAHash = Animator.StringToHash("Attack A");
        private static readonly int AttackBHash = Animator.StringToHash("Attack B");
        private static readonly int AttackCHash = Animator.StringToHash("Attack C");

        private Transform player;
        private Animator anim;
        private float attackInterval = 1f;
        private float lastAttackTime;

        // 三种攻击的权值
        private float weightA = 1f;
        private float weightB = 1f;
        private float weightC = 1f;

        private const float MinWeight = 0.2f;
        private const float WeightDecrease = 0.4f;
        private const float WeightIncrease = 0.2f;

        // 追击等待
        private bool isWaitingChase;
        private float waitChaseTimer;
        private const float WaitBeforeChase = 1f;

        public override void EnterState(Enemy enemy)
        {
            currentEnemy = enemy;
            player = GameObject.FindGameObjectWithTag("Player").transform;
            anim = currentEnemy.GetComponent<Animator>();
            currentEnemy.isAttacking = true;
            currentEnemy.isChasing = false;
            currentEnemy.isPatroling = false;
            currentEnemy.currentSpeed = 0f;

            // 重置权值
            weightA = 1f;
            weightB = 1f;
            weightC = 1f;

            // 进入状态立即执行一次攻击
            lastAttackTime = -attackInterval;
            isWaitingChase = false;
            waitChaseTimer = 0f;
        }

        public override void LogicUpdate()
        {
            if (currentEnemy == null) return;

            // 等待1秒后进行追击
            if (isWaitingChase)
            {
                waitChaseTimer -= Time.deltaTime;
                if (waitChaseTimer <= 0f)
                {
                    isWaitingChase = false;
                    currentEnemy.SwitchState(EnemyState.chaseState);
                }
                return;
            }

            if (Time.time - lastAttackTime >= attackInterval)
            {
                if (currentEnemy.CanAttackPlayer(currentEnemy.transform, player, currentEnemy.AttackRange))
                {
                    lastAttackTime = Time.time;
                    ExecuteRandomAttack();
                }
                else if (currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
                {
                    // 等待1秒后进行追击
                    isWaitingChase = true;
                    waitChaseTimer = WaitBeforeChase;
                }
                else
                {
                    currentEnemy.SwitchState(EnemyState.patrolState);
                }
            }
        }
        /// <summary>
        /// 攻击实现
        /// </summary>
        private void ExecuteRandomAttack()
        {
            int selectedIndex = SelectWeightedAttack();
            AdjustWeights(selectedIndex);

            FacePlayer();

            switch (selectedIndex)
            {
                case 0:     //第一种攻击
                    anim.SetTrigger(AttackAHash);
                    Debug.Log(0);
                    break;
                case 1:     //第二种攻击
                    anim.SetTrigger(AttackBHash);
                    Debug.Log(1);
                    break;
                case 2:     //第三种攻击
                    anim.SetTrigger(AttackCHash);
                    Debug.Log(2);
                    break;
            }
        }
        /// <summary>
        /// 随机选择一种攻击
        /// </summary>
        /// <returns></returns>
        private int SelectWeightedAttack()
        {
            float totalWeight = weightA + weightB + weightC;
            float randomValue = Random.Range(0f, totalWeight);

            if (randomValue < weightA)
                return 0;
            if (randomValue < weightA + weightB)
                return 1;
            return 2;
        }
        /// <summary>
        /// 攻击权值修改
        /// </summary>
        /// <param name="selectedIndex">攻击编号</param>
        private void AdjustWeights(int selectedIndex)
        {
            switch (selectedIndex)
            {
                case 0:
                    weightA = Mathf.Max(MinWeight, weightA - WeightDecrease);
                    weightB += WeightIncrease;
                    weightC += WeightIncrease;
                    break;
                case 1:
                    weightB = Mathf.Max(MinWeight, weightB - WeightDecrease);
                    weightA += WeightIncrease;
                    weightC += WeightIncrease;
                    break;
                case 2:
                    weightC = Mathf.Max(MinWeight, weightC - WeightDecrease);
                    weightA += WeightIncrease;
                    weightB += WeightIncrease;
                    break;
            }
        }
        /// <summary>
        /// 攻击时面向玩家
        /// </summary>
        private void FacePlayer()
        {
            if (player == null) return;
            Vector3 direction = (player.position - currentEnemy.transform.position).normalized;
            if (Mathf.Abs(direction.x) > 0.01f)
            {
                Vector3 scale = currentEnemy.transform.localScale;
                scale.x = direction.x > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
                currentEnemy.transform.localScale = scale;
            }
        }

        public override void PhysicsUpdate()
        {
            
        }

        public override void ExitState()
        {
            currentEnemy.isAttacking = false;
            isWaitingChase = false;
        }
    }
}
