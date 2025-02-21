using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class GuardStateManager : MonoBehaviour
{



    [SerializeField] private GuardStateContext context;

    public enum GuardStates
    {
        Patrol,
        Search,
        Attack,
        Chase,
        Stun
    }


    [HideInInspector]public GuardBaseState previousState;

    Dictionary<GuardStates,GuardBaseState> States = new Dictionary<GuardStates,GuardBaseState>();


    private GuardBaseState currentState;

    [HideInInspector] public GuardPatrolState patrolState = new GuardPatrolState();
    [HideInInspector] public GuardSearchState searchState = new GuardSearchState();
    [HideInInspector] public GuardAttackState attackState = new GuardAttackState();
    [HideInInspector] public GuardChaseState chaseState = new GuardChaseState();
    [HideInInspector] public GuardStunState stunState = new GuardStunState();


    private void Awake()
    {


        // Sets the initial state to patroling
        currentState = patrolState;

        Assert.IsNotNull(context,"No state context has been assigned");

    }


    private void InstantiateStates()
    {
        States.Add(GuardStates.Patrol, new GuardPatrolState(context));
    }

    private void Start()
    {
        currentState.EnterState(this);
        
    }

    private void Update()
    {

        //_targetSpotted = fieldOfView.targetSpotted;
        //_targetTag = fieldOfView.targetTag;

        // Every frame, pass context to the current state from this state manager
        currentState.UpdateState(this);
    }


    /// <summary>
    /// Sets the current state to the new state being passed
    /// </summary>
    /// <param name="state"> The state being swaped to </param>
    public void SwitchState(GuardBaseState state)
    {

        previousState = currentState;

        currentState.ExitState(this);
        currentState = state;
        
        //if (state == stunState && !wasStunned)
        //{
        //    wasStunned = true;
        //    currentState.EnterState(this);
        //    StartCoroutine(stunInputStopper());
        //}
        //else if (state != stunState)
        //{
        //    currentState.EnterState(this);
        //}
        currentState.EnterState(this);
    }

    //IEnumerator stunInputStopper()
    //{
        
    //    yield return new WaitForSeconds(5f);
    //    wasStunned = false;
    //    Debug.Log(wasStunned);
    //}
}
