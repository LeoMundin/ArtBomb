using FMOD.Studio;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{

    
    #region Variables

    private PlayerInput input;

    [SerializeField] private GameObject destinationMarker;
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private float pathHeight;
    [SerializeField] private float maxTravelRange;
    [SerializeField] private LineRenderer pathLineRenderer;
    [SerializeField] private Material pathMaterial;
    [SerializeField] private LayerMask nonNavigable;
    [SerializeField] private LayerMask defaceObject;
    [SerializeField] Animator playerAnimator;
    private Vector3 playerdestination;
    private Vector3 standLocation;
    private bool toSpray;
    private PlayerStateManager pm;
    [SerializeField] private Rigidbody rb;
    private EventInstance playerFootsteps2;




    private bool destinationSelected;
    private Vector3 mousePos;

    #endregion
    void Awake()
    {
        input = new PlayerInput();

        // excludes all layers except the chosen layer
        nonNavigable = ~nonNavigable;
        pm = GetComponent<PlayerStateManager>();
    }
    private void Update()
    {
            UpdateSound();
        if (navAgent.velocity.magnitude < 0.01f)
        {
            playerAnimator.SetBool("IsWalking", false);
            playerAnimator.SetBool("IsStopped", true);
        }
        else
        {
            playerAnimator.SetBool("IsWalking", true);
            playerAnimator.SetBool("IsStopped", false);
        }
    }

    void LateUpdate()
    {

         UpdatePathRenderer();

    }

    private void Start()
    {
        playerFootsteps2 = AudioManager_.instance.CreateInstance(FMODEvents.instance.PlayerFootSteps2);
    }


    public void OnMove()
    {


        if (!destinationSelected)
        {

            RaycastHit hit;
            //If player clicks on a defaceable object
            if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out hit, Mathf.Infinity, defaceObject))
            {
                //Get all of the potential deface spots the player can move to
                List<Marker> playerspots = new List<Marker>(hit.transform.gameObject.GetComponentsInChildren<Marker>());
                //AudioManager_.instance.PlayOneShot(FMODEvents.instance.PlayerFootSteps, pm.transform.position);

                Vector3 tempVector = new Vector3(100,100,100);
                //Sort through deface spots to find the nearest one to the player
                if (playerspots.Count > 0)
                {
                    foreach(Marker t in playerspots)
                    {
                        if (tempVector.magnitude >= (transform.position - t.transform.position).magnitude)
                        {
                            tempVector = transform.position - t.transform.position;
                            standLocation = new Vector3(t.transform.position.x, transform.position.y, t.transform.position.z);
                        }
                    }
                }

                destinationSelected = true;
                destinationMarker.transform.position = standLocation;
                destinationMarker.SetActive(true);
                navAgent.SetDestination(standLocation);
                playerdestination = standLocation;
                pathLineRenderer.enabled = true;

                toSpray = true;
                StartCoroutine(MovementCooldown());
                StartCoroutine(MovingToTarget(hit.collider.GetComponent<Health>()));
                
            }
            else if (Physics.Raycast(Camera.main.ScreenPointToRay(mousePos), out hit, Mathf.Infinity, nonNavigable))
            {
                // Enable marker.
                destinationSelected = true;
                destinationMarker.transform.position = hit.point;
                destinationMarker.SetActive(true);

                // Move to location.
                navAgent.SetDestination(hit.point);
                playerdestination = hit.point;

                // Play Audio.
                //UpdateSound();
                // Enable path line.
                pathLineRenderer.enabled = true;




                StartCoroutine(MovementCooldown());
            }

        }

    }


    private void UpdatePathRenderer()
    {

        Vector3[] pathCorners = navAgent.path.corners;
        
        // Create as many points on line renderer as there are corners in AI path.
        pathLineRenderer.positionCount = pathCorners.Length;
        pathLineRenderer.SetPosition(0, (pathCorners[0] + new Vector3(0, pathHeight, 0)));

        for (int i = 1; i < pathCorners.Length; i++)
        {
            pathLineRenderer.SetPosition(i, (pathCorners[i] + new Vector3(0, pathHeight, 0)));
        }

    }

    private void ForceSpray(GameObject sprayTarget)
    {
        if (toSpray && transform.position == standLocation)
        {
            pm.SwitchState(pm.defaceState);
            pm.defaceState.Spray(sprayTarget.GetComponent<Health>());
            toSpray = false;
        }
    }

    IEnumerator MovementCooldown()
    {
        yield return new WaitForSeconds(.5f);
        destinationMarker.SetActive(false);
        pathLineRenderer.enabled = false;
        destinationSelected = false;

    }

    IEnumerator MovingToTarget(Health health)
    {
        while (toSpray)
        {
            if (transform.position == standLocation && pm._sprayUsed)
            {
                pm.SwitchState(pm.defaceState);
                pm.defaceState.Spray(health);
                toSpray = false;
            }
            yield return null;
        }
        
    }

    private void UpdateSound()
    {
        if (navAgent.velocity.magnitude > 0.01f)
        {
            PLAYBACK_STATE playbackstate;
            playerFootsteps2.getPlaybackState(out playbackstate);
            if (playbackstate.Equals(PLAYBACK_STATE.STOPPED))
            {
                playerFootsteps2.start();
            }
        }
        else 
        {
            playerFootsteps2.stop(STOP_MODE.IMMEDIATE);
        }
    }


    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += ctx => OnMove();
        input.Player.Cursor.performed += ctx => mousePos = ctx.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Move.performed -= ctx => OnMove();
        input.Player.Cursor.performed -= ctx => mousePos = ctx.ReadValue<Vector2>();
    }
}