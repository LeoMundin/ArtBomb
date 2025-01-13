using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Rendering.PostProcessing;

[RequireComponent(typeof(SplineAnimate))]
public class GuardSearchState : GuardBaseState
{

    #region Variables

    private Vector3 searchTargetPos;

    private bool searchingForPlayer;

    private float minDistanceFromDestination = 1f;


    #endregion


    public override void EnterState(GuardStateManager manager)
    {

        // alter search location baed on tag
        switch (manager._targetTag)
        {
            case "Player":

                // Save the current pos of the player and set that as the navigation target.
                searchTargetPos = PlayerSingleton.Instance.playerObj.transform.position;
                
                break;

        }
    }

    public override void UpdateState(GuardStateManager manager)
    {

        //OnPlayerFound(manager);

        SearchLocation(manager);

    }

    public override void ExitState(GuardStateManager manager)
    {

    }


    private void OnPlayerFound(GuardStateManager manager)
    {
        // If the player comes close enough to be attacked and can be seen, then the guard will attack.
        float distanceFromPlayer = (manager.transform.position - PlayerSingleton.Instance.transform.position).magnitude;
        if (distanceFromPlayer <= manager._attackRange && manager._targetSpotted && manager._targetTag == "Player")
        {
            manager.SwitchState(manager.attackState);
        }
    }


    private void SearchLocation(GuardStateManager manager)
    {

        // Sets the current nav target as the ai destination.
        manager._navAgent.SetDestination(searchTargetPos);

        float distanceFromNavTarget = (manager.transform.position - searchTargetPos).magnitude;

        // Move to target destination until within the minimum distance range.
        if (distanceFromNavTarget <= minDistanceFromDestination)
        {

            // TODO
            PatrolSearchArea(manager);

            Debug.Log("finished search");

        }

    }

    private void PatrolSearchArea(GuardStateManager manager)
    {

        Debug.Log("Searching Area");
        // TODO

        // if the search was unsuccesful, return to patrol
        manager.SwitchState(manager.patrolState);


    }


}
