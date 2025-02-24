using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;
using UnityEngine.Assertions;

public class GuardStateContext : MonoBehaviour
{

    [Header("General")]
    public GuardStateMachine stateMachine;

    [Header("Patroling")]
    public Vector2[] patrolCheckpoints;


    public FOVDetection fieldOfView;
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

    private void Awake()
    {
        ValidateContext();
    }

    private void ValidateContext()
    {
        Assert.IsNotNull(stateMachine, string.Format("No State Machine assigned to {0}", this.name));
    }


}
