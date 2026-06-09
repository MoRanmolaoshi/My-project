using System.Collections.Generic;
using MFarm.AStar;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
namespace Mor.Enemy
{
    public class SlimeChaseState : BaseState
    {
        private Transform player;
        private Stack<MovementStep> chaseSteps;
        private Grid grid;
        private Vector2Int lastPlayerGridPos;
        private int rebuildCounter;
        private bool hasTriggeredSkill;  // 本次追击是否已触发过技能

        public override void EnterState(Enemy enemy)
        {
            currentEnemy = enemy;
            currentEnemy.isChasing = true;
            currentEnemy.isPatroling = false;
            currentEnemy.isWaiting = false;
            currentEnemy.currentSpeed = currentEnemy.chaseSpee;
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            player = playerObj != null ? playerObj.transform : null;
            chaseSteps = new Stack<MovementStep>();
            grid = Object.FindObjectOfType<Grid>();
            lastPlayerGridPos = Vector2Int.zero;
            rebuildCounter = 0;
            hasTriggeredSkill = false;
        }

        public override void LogicUpdate()
        {
            if (currentEnemy == null) return;

            if (currentEnemy.isWaiting)
            {
                // 等待中再次检测到玩家 → 继续追击
                if (currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
                {
                    currentEnemy.isWaiting = false;
                    currentEnemy.currentSpeed = currentEnemy.chaseSpee;
                    rebuildCounter = 10; // 立即重建路径
                }
                return;
            }

            // if (player == null)
            // {
            //     GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            //     if (playerObj == null) return;
            //     player = playerObj.transform;
            // }

            // 玩家离开巡逻范围 → 进入等待
            if (!currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
            {
                currentEnemy.isWaiting = true;
                currentEnemy.StartCoroutine(WaitThenPatrol());
            }
            //在追击过程中玩家进入技能范围 → 进入Skill状态，每次追击只触发一次
            if(currentEnemy.isChasing && !hasTriggeredSkill)
            {
                if(currentEnemy.CanAttackPlayer(currentEnemy.transform, player, currentEnemy.SkillRange))
                {
                    hasTriggeredSkill = true;
                    currentEnemy.SwitchState(EnemyState.skillState);
                }
            }
        }

        private IEnumerator WaitThenPatrol()
        {
            float timer = currentEnemy.waitTime;
            while (timer > 0f)
            {
                if (currentEnemy == null) yield break;

                // 等待过程中检测到玩家 → 取消等待，继续追击
                if (currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
                {
                    currentEnemy.isWaiting = false;
                    currentEnemy.currentSpeed = currentEnemy.chaseSpee;
                    rebuildCounter = 10;
                    yield break;
                }

                timer -= Time.deltaTime;
                yield return null;
            }

            // 等待结束，回到巡逻
            if (currentEnemy != null)
            {
                currentEnemy.isWaiting = false;
                currentEnemy.SwitchState(EnemyState.patrolState);
            }
        }

        public override void PhysicsUpdate()
        {
            if (currentEnemy == null || currentEnemy.isWaiting || player == null) return;

            if (grid == null)
            {
                grid = Object.FindObjectOfType<Grid>();
                if (grid == null) return;
            }

            // 每 10 帧或玩家移动了格子时重建路径
            rebuildCounter++;
            Vector2Int playerGridPos = (Vector2Int)grid.WorldToCell(player.position);
            if (rebuildCounter >= 10 || playerGridPos != lastPlayerGridPos)
            {
                rebuildCounter = 0;
                lastPlayerGridPos = playerGridPos;
                string sceneName = SceneManager.GetActiveScene().name;
                chaseSteps.Clear();
                AStar.Instance.BuildPath(sceneName,(Vector2Int)grid.WorldToCell(currentEnemy.transform.position),playerGridPos, chaseSteps);
            }

            if (chaseSteps.Count == 0) return;

            MovementStep step = chaseSteps.Pop();
            Vector3 targetWorldPos = currentEnemy.GetWorldPosition((Vector3Int)step.gridCoordinate);
            Vector2 newPos = Vector2.MoveTowards(currentEnemy.rb.position,targetWorldPos,currentEnemy.chaseSpee * Time.fixedDeltaTime);
            currentEnemy.rb.MovePosition(newPos);
        }

        public override void ExitState()
        {
            if (currentEnemy != null)
            {
                if(!currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
                {
                    currentEnemy.isChasing = false;
                    currentEnemy.isWaiting = false;
                    currentEnemy.currentSpeed = currentEnemy.patrolSpeed;
                }
                else
                {
                    //触发技能，进入Skill状态
                    currentEnemy.isChasing = false;
                    currentEnemy.isWaiting = false;
                    currentEnemy.isSkilling = true;
                }
            }
            
        }
    }
}
