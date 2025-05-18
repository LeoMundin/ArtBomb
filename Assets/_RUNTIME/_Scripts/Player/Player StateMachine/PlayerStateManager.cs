using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.Windows;
using UnityEngine.InputSystem;
using FMOD.Studio;
using UnityEngine.Events;

[RequireComponent(typeof(Projection))]
public class PlayerStateManager : MonoBehaviour
{

    #region Variables 


    public UnityEvent<PlayerBaseState> switchingState;
    [HideInInspector] public PlayerInput input;
    [HideInInspector] public NavMeshAgent navAgent;
    [HideInInspector] public PlayerMovement movement;
    [HideInInspector] public LookAtMouse lookToMouse;

    [Header("Paint Bomb Settings")]
    [HideInInspector] public Projection projection;
    public GameObject _ballPrefab;
    public Transform _barrelPivot;
    public Transform _ballSpawn;
    public ParticleSystem _launchParticles;
    public float maxThrowForce = 10;
    public float _rotateSpeed = 30;
    public int _bombAmmo;
    public Text _bombAmmoTextUI;
    //public Image _bombImage;



    [Header("Movement Settings")]
    [Header(" - Waypoint")]
    public UnityEngine.Color _outTravelRangeColour;
    public UnityEngine.Color _inTravelRangeColour;
    public GameObject _destinationMarker; [Tooltip("GameObject for the players target destination")]
    public LayerMask _nonNavigableLayer; [Tooltip("Mask for any walls or objects that the player does not want to walk on")]
    [Header(" - Path")]
    public LineRenderer _pathLineRenderer;
    public Material _pathMaterial;
    public float _maxTravelRange = 15f;
    public float _pathHeight = 0.5f;


    [Header("Defacing settings")]
    public LayerMask _defaceableLayer;
    public ParticleSystem _sprayEffect;
    public float _sprayRadius;
    public float _coolDownTime = 3f;
    public float _sprayDamage = 1f;
    public int _sprayCount;
    public bool _sprayUsed = false;
    public FOVDetection sprayFOVRangeVisual;
    public GameObject _fovGameobject;
    public Text _sprayReloadText;
    public Image sprayIconUI;



    [Header("Paint Gun Settings")]
    public int _bulletSpeed;
    public Transform _playerTransform;
    public LineRenderer _gunLineRenderer;
    public GameObject _bulletPrefab;
    public Transform _bulletSpawn;
    [HideInInspector] public bool _shootCooldown;
    public float _cooldownLength;
    public int _ammoCount;
    public Text _ammoCountTextUI;


    [Header("Interaction Settings")]
    public float _interactRange;


    [Header("animations")]
    public PlayerAnimatorController animatorController;


    [Header("Cursor")]
    public Texture2D _defaultCursor;
    public Texture2D _gunCursorTexture;
    public Texture2D _sprayCanCursorTexture;
    public Texture2D _bombCursorTexture;

    [Header("Audio")]
    public EventInstance playerFootsteps2;

    #region States

    private List<PlayerBaseState> stateList;
    private int stateIndex;

    public PlayerBaseState currentState;
    public PlayerBaseState previousState;

    [HideInInspector] public PlayerDefaceState defaceState = new PlayerDefaceState();
    [HideInInspector] public PlayerBombState bombState = new PlayerBombState();
    [HideInInspector] public PlayerIdleState idleState = new PlayerIdleState();
    [HideInInspector] public PlayerGunState gunState = new PlayerGunState();

    #endregion

    #endregion

    void Awake()
    {
        sprayFOVRangeVisual = GetComponent<FOVDetection>();
        movement = GetComponent<PlayerMovement>();
        lookToMouse = GetComponent<LookAtMouse>();

        // Sets intital state to movement
        currentState = idleState;
        previousState = idleState;

        input = new PlayerInput();

        // Instantiate Variables
        projection = this.GetComponent<Projection>();
        navAgent = GetComponent<NavMeshAgent>();



        stateList = new List<PlayerBaseState>() {  defaceState, bombState, gunState };


    }

    private void Start()
    {
        currentState.EnterState(this);
    }

    protected virtual void Update()
    {

        //Debug.Log(previousState.ToString());

        // Every frame, pass context to the current state from this state manager
        currentState.UpdateState(this);

    }

    /// <summary>
    /// Sets the current state to the new state being passed
    /// </summary>
    /// <param name="state"> The state being swapped to </param>
    public void SwitchState(PlayerBaseState state)
    {
        currentState.ExitState(this);
        currentState = state;
        currentState.EnterState(this);

        switchingState.Invoke(state);
    }

    private void CycleAbilities(InputAction.CallbackContext context)
    {
        
        stateIndex += (int)context.ReadValue<Vector2>().x;

        // Loops back around list if index is at either end of the list
        if (stateIndex < 0)
        {
            stateIndex = stateList.Count -1;
        }
        else if (stateIndex > stateList.Count -1)
        {
            stateIndex = 0;
        }

        SwitchState(stateList[stateIndex]);

    }

    private void Move()
    {
        if (currentState != idleState)
        {
            previousState = currentState;
            SwitchState(idleState);
        }
        
    }

    private void ReturnToPreviousState()
    {
        if (currentState == idleState)
        {
            SwitchState(previousState);
        }
    }

    #region Input Enable/Disable

    /// <summary>
    /// Subscribes abilities to inputs and switches the players state based on which input is pressed.
    /// </summary>
    private void OnEnable()
    {
        input.Enable();
        input.Abilities.AbilityCycle.performed += ctx => CycleAbilities(ctx);
        input.Abilities.PaintBomb.performed += ctx => SwitchState(bombState);
        input.Abilities.Deface.performed += ctx => SwitchState(defaceState);
        input.Abilities.PaintGun.performed += ctx => SwitchState(gunState);
        input.Player.Move.performed += ctx => Move();
        input.Player.Select.performed += ctx => ReturnToPreviousState();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Abilities.PaintBomb.performed -= ctx => SwitchState(bombState);
        input.Abilities.Deface.performed -= ctx => SwitchState(defaceState);
        input.Abilities.PaintGun.performed -= ctx => SwitchState(gunState);
        input.Player.Move.performed -= ctx => Move();
        input.Player.Select.performed -= ctx => ReturnToPreviousState();
    }

    #endregion

    #region Gun Cooldown
    private IEnumerator cooldown()
    {
        yield return new WaitForSeconds(_cooldownLength);
        _shootCooldown = false;
    }

    public void EngageCooldown()
    {
        StartCoroutine(cooldown());
    }
    #endregion

}
