using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmptyState : BaseState
{

    /// <summary>
    /// This is an empty state to prevent behaviour issues with the state manager class
    /// 
    /// DO NOT DELETE
    /// </summary>

    public override void EnterState(StateManager manager)
    {
        Debug.Log("Empty State");
    }

    public override void UpdateState(StateManager manager)
    {
        Debug.Log("Passing turn");
        manager.PassTurn();
    }

}
