using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Rendering.PostProcessing;
using static UnityEditor.FilePathAttribute;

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

        InvestigateLocation(manager);

    }

    public override void ExitState(GuardStateManager manager)
    {

    }


    private void OnPlayerFound(GuardStateManager manager)
    {
        // If the player comes close enough to be attacked and can be seen, then the guard will attack.
        float distanceFromPlayer = Vector3.Distance(manager.transform.position, PlayerSingleton.Instance.transform.position);
        if (distanceFromPlayer <= manager._attackRange && manager._targetSpotted && manager._targetTag == "Player")
        {
            manager.SwitchState(manager.attackState);
        }
    }

    /// <summary>
    /// Move to the search location and commence an area search.
    /// </summary>
    /// <param name="manager"></param>
    private void InvestigateLocation(GuardStateManager manager)
    {

        // Sets the current nav target as the ai destination.
        manager._navAgent.SetDestination(searchTargetPos);

        float distanceFromNavTarget = (manager.transform.position - searchTargetPos).magnitude;
        if (distanceFromNavTarget <= minDistanceFromDestination)
        {

            // TODO
            SearchArea(manager);

            Debug.Log("finished search");

        }

    }

    private void SearchArea(GuardStateManager manager)
    {
        
        List<Vector3> locationsToSearch = new List<Vector3>();

        // Gets a position to search in all directions arround the guard
        locationsToSearch.Add(FindSearchPos(manager.transform.forward, manager));
        locationsToSearch.Add(FindSearchPos(-manager.transform.forward, manager));
        locationsToSearch.Add(FindSearchPos(manager.transform.right, manager));
        locationsToSearch.Add(FindSearchPos(-manager.transform.right, manager));

        foreach (var location in locationsToSearch) 
        {
            Debug.Log(location);
        }

        Debug.Log(locationsToSearch.Count);

        // if the search was unsuccesful, return to patrol
        manager.SwitchState(manager.patrolState);


    }


    private Vector3 FindSearchPos(Vector3 direction, GuardStateManager manager)
    {
        for (int i = 0; i < 30; i++)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
            {
                result = hit.position;
                return true;
            }
        }

    }

}
