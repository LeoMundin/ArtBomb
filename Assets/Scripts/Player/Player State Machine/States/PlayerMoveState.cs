using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class PlayerMoveState : PlayerBaseState
{

    #region Variables

    private PlayerInput input;
    private NavMeshAgent agent;
    private PlayerStateManager StateManager;

    public bool destinationSelected;

    [Header("Waypoint")]
    [SerializeField] private GameObject _destinationMarker; [Tooltip("GameObject for the players target destidnation")]
    [SerializeField] private LayerMask _nonNavigableLayer; [Tooltip("Mask for any walls or objects that the player does not want to walk on")]

    [Header("Path")]
    [SerializeField] private UnityEngine.Color _inTravelRangeColour;
    [SerializeField] private UnityEngine.Color _outTravelRangeColour;
    [SerializeField] private LineRenderer _pathLineRenderer;
    [SerializeField] private Material _pathMaterial;
    [SerializeField] private float _maxTravelRange = 15f;
    [SerializeField] private float _pathHeight = 0.5f;


    #endregion


    void Awake()
    {

        input = new PlayerInput();

        Cursor.lockState = CursorLockMode.Confined;

        // excludes all layers except the chosen layer
        _nonNavigableLayer = ~_nonNavigableLayer;

        agent = GetComponent<NavMeshAgent>();
        StateManager = GetComponent<PlayerStateManager>();

    }

    public override void EnterState(PlayerStateManager manager) { }

    public override void UpdateState(PlayerStateManager manager)
    {
        _destinationMarker.SetActive(false);

        if (StateManager.currentState == StateManager.moveState)
        {

            _destinationMarker.SetActive(true);

        }


        float distanceFromTargetDestination = (transform.position - agent.destination).magnitude;

        if (distanceFromTargetDestination <= 0.5f && destinationSelected)
        {

            //manager.PassTurn(); TODO - SWITCH STATE
            agent.isStopped = true;
            destinationSelected = false;

        }
        else if (!destinationSelected)
        {
            OnMove(manager);

        }


    }


    public void OnMove(PlayerStateManager manager)
    {

      

        // Draws the player path
        OnDrawPath();

        Vector3 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, _nonNavigableLayer))
        {

            agent.isStopped = true;

            _destinationMarker.transform.position = hit.point;
            agent.SetDestination(hit.point);

            if (CalculatePath() <= _maxTravelRange && input.Player.Select.IsPressed())
            {
                destinationSelected = true;
                agent.isStopped = false;
            }
        }




    }

    private float CalculatePath()
    {
        // creates an array of the calculated path points
        Vector3[] corners = agent.path.corners;
        float fullDistance = 0f;

        //creates as many points on path as there are corners in ai path
        _pathLineRenderer.positionCount = corners.Length;
        _pathLineRenderer.SetPosition(0, (corners[0] + new Vector3(0, _pathHeight, 0)));

        for (int i = 1; i < corners.Length; i++)
        {
            _pathLineRenderer.SetPosition(i, (corners[i] + new Vector3(0, _pathHeight, 0)));
            fullDistance += Vector3.Distance(corners[i - 1], corners[i]);
        }


        // returns the collated path length
        return fullDistance;

    }

    void OnDrawPath()
    {
        if (CalculatePath() <= _maxTravelRange)
        {
            _pathMaterial.color = _inTravelRangeColour;
        }
        else
        {
            _pathMaterial.color = _outTravelRangeColour;
        }
    }


    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();

    }
}
