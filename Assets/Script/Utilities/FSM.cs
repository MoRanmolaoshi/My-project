using System.Collections;
using System.Collections.Generic;
using Mor.Enemy;
using UnityEngine;

public class FSM : Singleton<FSM>
{
    public Dictionary<EnemyState,BaseState> states = new Dictionary<EnemyState, BaseState>();
    public BaseState currentState;
    public void AddState(EnemyState state, BaseState baseState)
    {
        if(states.ContainsKey(state))
        {
            return;
        }
        else
        {
            states.Add(state, baseState);
        }
    }
    public void SwitchState(EnemyState state,Enemy currentEnemy)
    {
        if(states.ContainsKey(state))
        {
            if(currentState != null)
            {
                currentState.ExitState();
            }
            currentState = states[state];
            currentState.EnterState(currentEnemy);
        }
    }
    public void LogicUpdate()
    {
        if(currentState != null)
        {
            currentState.LogicUpdate();
        }
    }
    public void PhysicsUpdate()
    {
        if(currentState != null)
        {
            currentState.PhysicsUpdate();
        }
    } 
}
