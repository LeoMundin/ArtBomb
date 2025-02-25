using System.Collections.Generic;
using UnityEngine;

public class GuardSearchState : GuardBaseState
{

    /// <summary>
    /// Constructs this class passing the context to the base constructor.
    /// </summary>
    /// <param name="context"> class containing variables needed by guard states. </param>
    public GuardSearchState(GuardStateContext context) : base(context) { }


    #region Variables

    private Vector3 searchTargetPos;

    private bool searchingArea;
    private bool onCooldown;

    private float minDistanceFromDestination = 1f;

    private Queue<Vector3> locationsToSearch = new Queue<Vector3>();

    #endregion


    public override void EnterState()
    {

        //// alter search target based on tag
        //switch (manager._targetTag)
        //{
        //    case "Player":

        //        // Save the current pos of the player and set that as the navigation target.
        //        searchTargetPos = PlayerSingleton.Instance.playerObj.transform.position;
                
        //        break;

        //}

    }


    public override void UpdateState()
    {


        if (!onCooldown)
        {

            InvestigateLocation(manager);

            manager.StartCoroutine(Cooldown());

        }

    }


    public override void TransitionState()
    {

    }


    #region Search Behavior


    /// <summary>
    /// moves to the search position, then creates a grid for it to search before returning to patrol.
    /// </summary>
    private void InvestigateLocation(GuardStateMachine manager)
    {

        // Initial search 
        if (!searchingArea)
        {

            manager._navAgent.SetDestination(searchTargetPos);

            if (Vector3.Distance(manager.transform.position, searchTargetPos) <= minDistanceFromDestination)
            {

                GenerateSearchArea(manager);

                searchingArea = true;

            }

        }
        // Grid search
        else
        {

            // When there are no more search points left, return to patrol
            if (locationsToSearch.Count == 0)
            {
                searchingArea = false;
                manager.SwitchState(manager.patrolState);
            }

            // Move to next search location then remove it once it has been searched
            manager._navAgent.SetDestination(locationsToSearch.Peek());
            if (Vector3.Distance(manager.transform.position, locationsToSearch.Peek()) <= minDistanceFromDestination)
            {

                locationsToSearch.Dequeue();

            }

        }

    }


    ///// <summary>
    ///// Adds 4 positions to search to the list of areas to search
    ///// </summary>
    //private void GenerateSearchArea(GuardStateMachine manager)
    //{

    //    locationsToSearch.Enqueue(FindSearchPos(manager.transform.position + new Vector3(0,0,3), manager));
    //    locationsToSearch.Enqueue(FindSearchPos(manager.transform.position + new Vector3(0, 0, -3), manager));
    //    locationsToSearch.Enqueue(FindSearchPos(manager.transform.position + new Vector3(3, 0, 0), manager));
    //    locationsToSearch.Enqueue(FindSearchPos(manager.transform.position + new Vector3(-3, 0, 0), manager));

    //}


    //private Vector3 FindSearchPos(Vector3 direction, GuardStateMachine manager)
    //{

    //    for (int i = 0; i < 30; i++)
    //    {
    //        NavMeshHit hit;
    //        if (NavMesh.SamplePosition(direction, out hit, 1.0f, NavMesh.AllAreas))
    //        { 
    //            return hit.position;
    //        }
    //    }

    //    return Vector3.zero;

    //}


    #endregion


    /// <summary>
    /// Cooldown inbetween each search area
    /// </summary>
    //IEnumerator Cooldown()
    //{
    //    onCooldown = true;

    //    yield return new WaitForSeconds(1.5f);

    //    onCooldown = false;
    //}


}
