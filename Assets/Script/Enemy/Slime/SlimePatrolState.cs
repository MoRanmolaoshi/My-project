using System.Collections.Generic;
using MFarm.AStar;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mor.Enemy
{
    public class SlimePatrolState : BaseState
    {
        private Stack<MovementStep> movementSteps;
        private Vector2Int homePosition;
        private Vector3 targetWorldPos;
        private Grid grid;
        private float waitTimer;
        private bool homeSet;
        private bool hasPath;
        private bool isWaitingAtTarget;

        public override void EnterState(Enemy enemy)
        {
            currentEnemy = enemy;
            currentEnemy.isPatroling = true;
            movementSteps = new Stack<MovementStep>();
            homeSet = false;
            hasPath = false;
            isWaitingAtTarget = false;
            waitTimer = 0f;
        }

        public override void LogicUpdate()
        {
            if (currentEnemy.CanChasePlayer(currentEnemy.transform, currentEnemy.wanderRange, LayerMask.GetMask("Player")))
            {
                currentEnemy.SwitchState(EnemyState.chaseState);
                Debug.Log("进入追击状态");
            }
        }

        public override void PhysicsUpdate()
        {
            if (currentEnemy == null) return;
            if (currentEnemy.isChasing || currentEnemy.isWaiting) return;

            if (grid == null)
            {
                grid = Object.FindObjectOfType<Grid>();
                if (grid == null) return;
            }

            if (!homeSet)
            {
                homePosition = (Vector2Int)grid.WorldToCell(currentEnemy.transform.position);
                homeSet = true;
            }

            if (isWaitingAtTarget)
            {
                waitTimer -= Time.fixedDeltaTime;
                if (waitTimer <= 0f)
                    isWaitingAtTarget = false;
                return;
            }

            if (hasPath)
            {
                if (Vector3.Distance(currentEnemy.transform.position, targetWorldPos) > Setting.pixelSize)
                {
                    Vector2 newPos = Vector2.MoveTowards(
                        currentEnemy.rb.position,
                        targetWorldPos,
                        currentEnemy.patrolSpeed * Time.fixedDeltaTime
                    );
                    currentEnemy.rb.MovePosition(newPos);
                    return;
                }

                if (movementSteps.Count > 0)
                {
                    MovementStep step = movementSteps.Pop();
                    targetWorldPos = currentEnemy.GetWorldPosition((Vector3Int)step.gridCoordinate);
                    return;
                }

                hasPath = false;
                currentEnemy.isPatroling = false;
                currentEnemy.isIdle = true;
                waitTimer = currentEnemy.waitTime;
                isWaitingAtTarget = true;
                return;
            }

            Vector2Int targetGridPos = homePosition + new Vector2Int(
                Random.Range(-currentEnemy.wanderRange, currentEnemy.wanderRange + 1),
                Random.Range(-currentEnemy.wanderRange, currentEnemy.wanderRange + 1)
            );

            string sceneName = SceneManager.GetActiveScene().name;
            movementSteps.Clear();
            AStar.Instance.BuildPath(sceneName, (Vector2Int)grid.WorldToCell(currentEnemy.transform.position), targetGridPos, movementSteps);

            if (movementSteps.Count > 0)
            {
                hasPath = true;
                currentEnemy.isPatroling = true;
                currentEnemy.isIdle = false;
                MovementStep step = movementSteps.Pop();
                targetWorldPos = currentEnemy.GetWorldPosition((Vector3Int)step.gridCoordinate);
            }
            else
            {
                isWaitingAtTarget = true;
                waitTimer = currentEnemy.waitTime;
            }
        }
        public override void ExitState()
        {
            if (currentEnemy != null)
                currentEnemy.isPatroling = false;
            hasPath = false;
            isWaitingAtTarget = false;
        }
    }
}
