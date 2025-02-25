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
    public NavMeshAgent navAgent;
    public Transform meshTransform;

    [Header("Patrol")]
    [SerializeField] private PatrolCheckpointCollector patrolCheckpointCollector;
    [HideInInspector] public Queue<Vector3> patrolCheckpoints;

    [Header("Search")]
    public Vector3 targetSearchPosition;
    //public FOVDetection fieldOfView;
    ////private bool wasStunned;

    //public bool _targetSpotted;
    //public string _targetTag;
    //public bool hasSpawned = false;

    ////[Header("Search State")]

    //[Header("Patrol State")]
    //public SplineAnimate _splineAnimator;
    //public Vector3 lastPosOnPatrolPath;
    //public bool _hasLeftPatrol;


    //[Header("Attack State")]
    //public float _attackCooldown = 5f;
    //public float _attackRange = 2f;
    //public float _attackDamage = 1f;
    //public GameObject _fovVisualization;

    //[Header("Attack State")]
    //public float _chaseRange = 3f;

    private void Awake()
    {
        ValidateContext();
    }

    private void ValidateContext()
    {

        #region General
        Assert.IsNotNull(stateMachine, string.Format("No {0} assigned to {1}", stateMachine, this.name));
        Assert.IsNotNull(navAgent, string.Format("No {0} assigned to {1}", navAgent, this.name));
        Assert.IsNotNull(meshTransform, string.Format("No {0} assigned to {1}", meshTransform, this.name));
        #endregion


        #region Patrolling
        Assert.IsNotNull(patrolCheckpointCollector, string.Format("No {0} assigned to {1}", patrolCheckpointCollector, this.name));
        patrolCheckpoints = patrolCheckpointCollector.patrolCheckpoints;
        #endregion

    }


}
