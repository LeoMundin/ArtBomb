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
    public MeshRenderer fovMeshRenderer;
    public Transform fovTargetTransform;
    public LayerMask fovTargetLayerMask;

    [Header("Patrol")]
    [SerializeField] private PatrolCheckpointCollector patrolCheckpointCollector;
    public Queue<Vector3> patrolCheckpoints { get; private set; }

    [Header("Attack")]
    public FOVDetection guardFOVDetection;
    public Transform projectileSpawnPointTransform;
    public GameObject projectilePrefab;
    public float ATTACK_COOLDOWN_DURATIION = 1.5f;
    public float PROJECTILE_SPEED = 1f;
    public float ATTACK_RANGE = 4f;

    [Header("Stun")]
    public float stunDuration = 3f;
    public float STUN_REDUCTION_AMOUNT = 0.5f;

    [Header("Chase")]
    public float CHASE_RANGE = 5f;

    [Header("Search")]
    public float SEARCH_DURATION = 2f;
    public bool hasAlreadySeenDefacedPainting;

    [Header("Investigate Camera")]
    public Transform controlRoomTransform;


    private void Awake()
    {
        ValidateContext();
    }

    // TODO : add assersions for all of the variables to prevent them not being assigned.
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

    /// <summary>
    /// Turns the fov mesh renderer and fov detection scripts on or off. 
    /// </summary>
    /// <param name="fovStatus"> The desired "enabled" status for the fov detection and renderer. </param>
    public void ToggleFOV( bool fovStatus)
    {
        fovMeshRenderer.enabled = fovStatus;
        guardFOVDetection.enabled = fovStatus;
    }

    void OnDrawGizmosSelected()
    {
        // Draw the chase range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(meshTransform.position, CHASE_RANGE);
    }

}
