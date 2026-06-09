using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mor.Enemy
{
    public class SlimeIdleState : BaseState
    {
        public override void EnterState(Enemy enemy)
        {
            currentEnemy = enemy;
            currentEnemy.isIdle = true;
        }

        public override void LogicUpdate()
        {
           
        }

        public override void PhysicsUpdate()
        {
            
        }
        public override void ExitState()
        {
            currentEnemy.isIdle = false;
        }
    }
    
}
