using FMOD.Studio;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Assertions;
using UnityEngine.Assertions.Must;

public class GuardStateContext : MonoBehaviour
{

    #region Variables

    [Header("General")]
    public GuardAnimatorController animatorController;
    public float DESTINATION_ACCEPTANCE_RANGE = 2f;
    public GuardStateMachine stateMachine;
    public NavMeshAgent navAgent;
    public FOVDetection guardFOVDetection;
    public FOVRenderer fovRenderer;
    public MeshRenderer fovMeshRenderer;
    public Transform detectedTargetTransform;
    public Transform guardMeshTransform; 
    public musicControler musicControler;

    [Header("Patrol")]
    public int LOOK_AROUND_CHANCE = 50;
    [SerializeField] private PatrolCheckpointCollector patrolCheckpointCollector;
    [HideInInspector] public Queue<Vector3> patrolCheckpoints {get;private set;}

    [Header("Search")]
    public float GRID_SEARCH_RANGE = 5f;
    public GameObject searchEffect;

    [Header("Attack")]
    public float ATTACK_COOLDOWN_DURATIION = 1.5f;
    public float ATTACK_RANGE = 4f;
    public float PROJECTILE_SPEED = 1f;
    public LayerMask playerLayer;
    public Transform projectileSpawnPointTransform;
    public GameObject projectilePrefab;
    public GameObject chargingEffectPrefab;
        

    [Header("Chase")]
    public float CHASE_RANGE  = 5f;


    [Header("Stun")]
    public float STUN_REDUCTION_AMOUNT = 0.5f;
    public float stunDuration = 3f;
    public GameObject stunEffect;

    [Header("Investigate Camera")]
    public Transform controlRoomTransform;

    #endregion


    private void Awake()
    {
        musicControler = FindFirstObjectByType<musicControler>();

        patrolCheckpoints = patrolCheckpointCollector.patrolCheckpoints;

        fovMeshRenderer = fovRenderer.GetComponent<MeshRenderer>();

        AssertContext();
    }

    /// <summary>
    /// Asserts all of the variables used in the Guard State context, to ensure that everything is assigned an appropriate value.
    /// </summary>
    private void AssertContext()
    {

        string NOT_NULL_MESSAGE_FORMAT = "No {0} assigned to {1}.";
        string NOT_EQUAL_MESSAGE_FORMAT = "{0} cannot be equal to 0 on {1}";

        #region General
        Assert.IsNotNull(animatorController, string.Format(NOT_NULL_MESSAGE_FORMAT, animatorController, this.name));
        Assert.IsNotNull(stateMachine, string.Format(NOT_NULL_MESSAGE_FORMAT, stateMachine, this.name));
        Assert.IsNotNull(navAgent, string.Format(NOT_NULL_MESSAGE_FORMAT, navAgent, this.name));
        Assert.IsNotNull(guardFOVDetection, string.Format(NOT_NULL_MESSAGE_FORMAT, guardFOVDetection, this.name));
        Assert.IsNotNull(fovRenderer, string.Format(NOT_NULL_MESSAGE_FORMAT, fovRenderer, this.name));
        Assert.IsNotNull(fovMeshRenderer, string.Format(NOT_NULL_MESSAGE_FORMAT, fovMeshRenderer, this.name));
        Assert.IsNotNull(guardMeshTransform, string.Format(NOT_NULL_MESSAGE_FORMAT, guardMeshTransform, this.name));
        Assert.AreNotEqual(0, DESTINATION_ACCEPTANCE_RANGE, string.Format(NOT_EQUAL_MESSAGE_FORMAT, DESTINATION_ACCEPTANCE_RANGE, this.name));

        #endregion


        #region Patrol

        Assert.AreNotEqual(0, LOOK_AROUND_CHANCE, string.Format(NOT_EQUAL_MESSAGE_FORMAT, LOOK_AROUND_CHANCE, this.name));
        Assert.IsNotNull(patrolCheckpointCollector, string.Format(NOT_NULL_MESSAGE_FORMAT, patrolCheckpointCollector, this.name));
        Assert.IsNotNull(patrolCheckpoints, string.Format("{0} failed to fill on {1}, please check that the {2} has child objects assigend to it.", patrolCheckpoints, this.name, patrolCheckpointCollector));

        #endregion


        #region Search

        Assert.AreNotEqual(0, GRID_SEARCH_RANGE, string.Format(NOT_EQUAL_MESSAGE_FORMAT, GRID_SEARCH_RANGE, this.name));

        #endregion


        #region Attack

        Assert.AreNotEqual(0, ATTACK_COOLDOWN_DURATIION, string.Format(NOT_EQUAL_MESSAGE_FORMAT, ATTACK_COOLDOWN_DURATIION, this.name));
        Assert.AreNotEqual(0, ATTACK_RANGE, string.Format(NOT_EQUAL_MESSAGE_FORMAT, ATTACK_RANGE, this.name));
        Assert.AreNotEqual(0, PROJECTILE_SPEED, string.Format(NOT_EQUAL_MESSAGE_FORMAT, PROJECTILE_SPEED, this.name));
        Assert.IsNotNull(projectileSpawnPointTransform, string.Format(NOT_NULL_MESSAGE_FORMAT, projectileSpawnPointTransform, this.name));
        Assert.IsNotNull(projectilePrefab, string.Format(NOT_NULL_MESSAGE_FORMAT, projectilePrefab, this.name));

        #endregion


        #region Chase

        Assert.AreNotEqual(0, CHASE_RANGE, string.Format(NOT_EQUAL_MESSAGE_FORMAT, CHASE_RANGE, this.name));

        #endregion


        #region Stun

        Assert.AreNotEqual(0, STUN_REDUCTION_AMOUNT, string.Format(NOT_EQUAL_MESSAGE_FORMAT, STUN_REDUCTION_AMOUNT, this.name));
        Assert.AreNotEqual(0, stunDuration, string.Format(NOT_EQUAL_MESSAGE_FORMAT, stunDuration, this.name));

        #endregion


        #region Investigate Camera

        Assert.IsNotNull(controlRoomTransform, string.Format(NOT_NULL_MESSAGE_FORMAT, controlRoomTransform, this.name));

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

}
