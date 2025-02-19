using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Windows;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(SplineAnimate))]
[RequireComponent(typeof(FOVDetection))]
public class GuardStateManager : MonoBehaviour
{

    #region Variables 

    private FOVDetection fieldOfView;
    //private bool wasStunned;
    public NavMeshAgent _navAgent;
    public bool _targetSpotted;
    public string _targetTag;
    public bool hasSpawned = false;

    //[Header("Search State")]

    [Header("Patrol State")]
    public SplineAnimate _splineAnimator;
    public Vector3 lastPosOnPatrolPath;
    public bool _hasLeftPatrol;


    [Header("Attack State")]
    public float _attackCooldown = 5f;
    public float _attackRange = 2f;
    public float _attackDamage = 1f;
    public GameObject _fovVisualization;

    [Header("Attack State")]
    public float _chaseRange = 3f;


    #region States

    [HideInInspector]public GuardBaseState previousState;
    private GuardBaseState currentState;

    [HideInInspector] public GuardPatrolState patrolState = new GuardPatrolState();
    [HideInInspector] public GuardSearchState searchState = new GuardSearchState();
    [HideInInspector] public GuardAttackState attackState = new GuardAttackState();
    [HideInInspector] public GuardChaseState chaseState = new GuardChaseState();
    [HideInInspector] public GuardStunState stunState = new GuardStunState();


    #endregion

    #endregion

    private void Awake()
    {
        // Sets the initial state to patroling
        currentState = patrolState;

        // Instantiate Variables
        _navAgent = GetComponent<NavMeshAgent>();
        _splineAnimator = GetComponent<SplineAnimate>();
        fieldOfView = GetComponent<FOVDetection>();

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
