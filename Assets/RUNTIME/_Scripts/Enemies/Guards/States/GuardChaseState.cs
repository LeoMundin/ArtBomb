using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardChaseState : GuardBaseState
{

    // Constructor
    public GuardChaseState(GuardStateContext context) : base(context) { }

    public override void EnterState()
    {

        //Debug.Log("Chasing");


        //manager._navAgent.SetDestination(PlayerSingleton.Instance.transform.position);

    }

    public override void UpdateState( )
    {

        //float distanceFromPlayer = Vector3.Distance(manager.transform.position, PlayerSingleton.Instance.transform.position);
        //if (distanceFromPlayer >= manager._chaseRange && !manager._targetSpotted && manager._targetTag != "Player")
        //{
        //    manager.SwitchState(manager.searchState);
        //}
        //else if (distanceFromPlayer <= manager._attackRange && !manager._targetSpotted && manager._targetTag == "Player")
        //{
        //    manager.SwitchState(manager.attackState);
        //}

    }

    public override void TransitionState()
    {

    }

}
