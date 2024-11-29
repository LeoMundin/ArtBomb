using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Windows;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(SplineAnimate))]
public class GuardStateManager : MonoBehaviour
{

    #region Variables 

    public NavMeshAgent _navAgent;

    //[Header("Search State")]

    [Header("Patrol State")]
    public SplineAnimate _splineAnimator;

    [Header("Attack State")]
    public float _attackCooldown = 5f;
    public float _attackRange = 3f;
    public GameObject _fovVisualization;

    #region States

    private GuardBaseState currentState;

    [HideInInspector] public GuardPatrolState patrolState = new GuardPatrolState();
    [HideInInspector] public GuardSearchState searchState = new GuardSearchState();
    [HideInInspector] public GuardAttackState attackState = new GuardAttackState();


    #endregion

    #endregion

    private void Awake()
    {
        // Sets the initial state to patroling
        currentState = patrolState;

        // Instantiate Variables
        _navAgent = GetComponent<NavMeshAgent>();
        _splineAnimator = GetComponent<SplineAnimate>();

    }

    private void Start()
    {
        currentState.EnterState(this);
        
    }

    private void Update()
    {
        // Every frame, pass context to the current state from this state manager
        currentState.UpdateState(this);
    }


    /// <summary>
    /// Sets the current state to the new state being passed
    /// </summary>
    /// <param name="state"> The state being swaped to </param>
    public void SwitchState(GuardBaseState state)
    {
        currentState.ExitState(this);
        currentState = state;
        currentState.EnterState(this);
    }

    
    // Called by FOV detection.
    public void OnPlayerDetection()
    {
        SwitchState(searchState);
    }


}
