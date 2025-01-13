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
        float distanceFromPlayer = (manager.transform.position - PlayerSingleton.Instance.transform.position).magnitude;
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
        
        // TODO

        NavMeshHit hit;
        if (NavMesh.SamplePosition(manager.transform.position, out hit, 4.0f, NavMesh.AllAreas) && locationsToSearch.Count == 0)
        {
            
            locationsToSearch.Add(hit.position);
            
            locationsToSearch = FindSearchPos(locationsToSearch,manager);

            

        }

       


        // if the search was unsuccesful, return to patrol
        manager.SwitchState(manager.patrolState);


    }


    private List<Vector3> FindSearchPos(List<Vector3> currentPos, GuardStateManager manager)
    {
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(manager.transform.position, out hit, 4.0f, NavMesh.AllAreas) && currentPos.Count < 4)
        {
            Debug.Log(currentPos.Count);
            foreach (Vector3 location in currentPos)
            {
                if (Vector3.Distance(location, hit.position) > 1)
                {
                    currentPos.Add(location);
                    FindSearchPos(currentPos, manager);

                }
            }
        }
        else if (currentPos.Count >= 4)
        {
            return currentPos;
        }

        return null;
    }


}
