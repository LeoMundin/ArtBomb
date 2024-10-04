using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    // makes and allows to edit the fov circle in unity
    public float radius;
    [Range(0, 360)]
    public float angle;

    public GameObject playerRef;

    [Tooltip("target mask is put on the player alowing the fov to find the player/target")]
    [SerializeField] private LayerMask targetMask;
    [Tooltip("obstruct mask is put on the walls and blocks the fov")]
    [SerializeField] private LayerMask obstructMask;

    public bool canSeePlayer;

    private void Start()
    {
        // finds the player for the fov
        playerRef = PlayerSingleton.Instance.playerObj;
        StartCoroutine(FOVRoutine());
    }

    // looks for player and makes it slower find for performance
    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }

    }

    /// <summary>
    /// decect the player if in fov and finds how far the player is
    /// then makes the FOVeditor script draw a line to the player
    /// </summary>
    private void FieldOfViewCheck()
    {
        // finds the player through raycasting and the layer masks
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);

        // detects if the ray finds the player
        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            // finds the angle to the player
            if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                // player has been seen
                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructMask))
                {
                    canSeePlayer = true;
                    Debug.Log("Player Spotted!");


                }
                // the player cant be seen
                else
                {
                    canSeePlayer = false;
                }
            }
            else
                canSeePlayer = false;
        }
        else if (canSeePlayer)
            canSeePlayer = false;
    }
}
