using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(NavMeshAgent))]
public class PlayerMoveState : BaseState
{

    #region Variables

    private PlayerInput input;
    private NavMeshAgent agent;
    private PlayerStateManager StateManager;
    
    private bool inputPressed;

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

    public override void EnterState(StateManager manager)
    {
        // What to do when this entity is active
        //Debug.Log("Move");
    }

    public override void UpdateState(StateManager manager)
    {
        _destinationMarker.SetActive(false);

        if (StateManager.currentState == StateManager.moveState)
        {

            _destinationMarker.SetActive(true);

        }


        OnMove();

    }


    public void OnMove()
    {

        if (inputPressed)
        {
            agent.isStopped = false;
            if (CalculatePath() < 1)
            {
                inputPressed = false;
                GameManagerSingleton.Instance.managerObject.GetComponent<TurnManager>().OnProgressTurnOrder();
            }

        }



        Vector3 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, _nonNavigableLayer) && !inputPressed)
        {

            _destinationMarker.transform.position = hit.point;

            agent.isStopped = true;
            agent.SetDestination(hit.point);

            if (CalculatePath() <= _maxTravelRange)
            {
                _pathMaterial.color = _inTravelRangeColour;

                if (input.Player.Select.IsPressed())
                {
                    inputPressed = true;
                }
            }
            else
            {
                _pathMaterial.color = _outTravelRangeColour;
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
            _pathLineRenderer.SetPosition(i, (corners[i]+ new Vector3(0, _pathHeight, 0)));
            fullDistance += Vector3.Distance(corners[i - 1], corners[i]);
        }

        // returns the collated path length
        return fullDistance;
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
