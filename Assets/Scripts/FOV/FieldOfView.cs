using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class FieldOfView : MonoBehaviour
{
    #region Variables

    public UnityEvent OnDetected;

    

    public float viewRadius;
    [Range(0, 360)]
    public float viewAngle;

    // Reference to the player object
    public GameObject playerRef;

    // Layer masks to determine what is considered a target and what can obstruct the view
    [Tooltip("target mask is put on the player allowing the fov to find the player/target")]
    [SerializeField] private LayerMask targetMask;

    [Tooltip("obstruct mask is put on the walls and blocks the fov")]
    [SerializeField] private LayerMask obstacleMask;

    [HideInInspector] public bool canSeePlayer;


    [Header("Visualization")]

    // Mesh resolution for FOV visualization
    [SerializeField] private float meshResolution;
    [SerializeField] private float edgeDstThreshold;

    [SerializeField] private int edgeResolveIterations;

    [SerializeField] private MeshFilter viewMeshFilter;

    private Mesh viewMesh; // The mesh used for visualizing the FOV


    #endregion

    private void Start()
    {
        // Initialize the view mesh and assign it to the mesh filter
        viewMesh = new Mesh();
        viewMesh.name = "View Mesh";
        viewMeshFilter.mesh = viewMesh;

        // Get the player reference from a singleton instance
        playerRef = PlayerSingleton.Instance.playerObj;

        // Start the field of view routine
        StartCoroutine(FOVRoutine());
    }

    private void LateUpdate()
    {
        // Draw the FOV after all other updates (e.g., rotations and physics)
        DrawFOV();
    }

    // Coroutine that checks for the player's visibility at regular intervals
    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f); // Wait time between checks

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }

    /// <summary>
    /// Detects if the player is in the field of view and calculates the distance to the player.
    /// If the player is detected, it updates the visibility state.
    /// </summary>
    private void FieldOfViewCheck()
    {
        // Check for colliders within the view radius that match the target mask
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        // If any targets are found
        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            // Check if the target is within the FOV angle
            if (Vector3.Angle(transform.forward, directionToTarget) < viewAngle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                // Check if there are no obstacles blocking the view
                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstacleMask))
                {
                    canSeePlayer = true; // Player is visible
                    Debug.Log("Player Spotted!");







                    OnDetected.Invoke();

                    StartCoroutine(DeathDelay());
                }
                else
                {
                    // Player is not visible due to obstruction
                    canSeePlayer = false; 
                }
            }
            else canSeePlayer = false; // Player is not in the FOV angle
        }
        else if (canSeePlayer) canSeePlayer = false; // No targets found, update visibility
    }

    IEnumerator DeathDelay()
    {
        yield return new WaitForSeconds(0.7f);
        SceneManager.LoadScene("DeathScene");
    }

    #region FOV Visualization

    /// <summary>
    /// Further explanation on this system can be found here : https://youtu.be/73Dc5JTCmKI?si=FYc0ZliezPv7LQAB
    /// </summary>

    // Draws the field of view mesh
    void DrawFOV()
    {
        int stepCount = Mathf.RoundToInt(viewAngle * meshResolution); // Calculate number of steps based on the angle
        float stepAngleSize = viewAngle / stepCount; // Angle size for each step
        List<Vector3> viewPoints = new List<Vector3>(); // List to store calculated view points
        ViewCastInfo oldViewCast = new ViewCastInfo(); // Store previous view cast info

        for (int i = 0; i <= stepCount; i++)
        {
            float angle = transform.eulerAngles.y - viewAngle / 2 + stepAngleSize * i; // Calculate the current angle
            ViewCastInfo newViewCast = ViewCast(angle); // Perform a view cast

            // Check for edges between the old and new view casts
            if (i > 0)
            {
                bool edgeDstThresholdExceeded = Mathf.Abs(oldViewCast.dst - newViewCast.dst) > edgeDstThreshold;
                if (oldViewCast.hit != newViewCast.hit || (oldViewCast.hit && newViewCast.hit && edgeDstThresholdExceeded))
                {
                    // Find the edge info
                    EdgeInfo edge = FindEdge(oldViewCast, newViewCast); 
                    if (edge.pointA != Vector3.zero)
                    {
                        viewPoints.Add(edge.pointA);
                    }
                    if (edge.pointB != Vector3.zero)
                    {
                        viewPoints.Add(edge.pointB);
                    }
                }
            }

            viewPoints.Add(newViewCast.point); // Add the new view cast point
            oldViewCast = newViewCast; // Update the old view cast
        }

        // Create the mesh for the FOV
        int vertexCount = viewPoints.Count + 1; // Total number of vertices
        Vector3[] vertices = new Vector3[vertexCount]; // Array to hold vertices
        int[] triangles = new int[(vertexCount - 2) * 3]; // Array for the mesh triangles

        vertices[0] = Vector3.zero; // Set the center point
        for (int i = 0; i < vertexCount - 1; i++)
        {
            vertices[i + 1] = transform.InverseTransformPoint(viewPoints[i]); // Convert view points to local space

            // Define triangles for the mesh
            if (i < vertexCount - 2)
            {
                triangles[i * 3] = 0; // Center point
                triangles[i * 3 + 1] = i + 1; // Current vertex
                triangles[i * 3 + 2] = i + 2; // Next vertex
            }
        }

        // Update the mesh with new vertices and triangles
        viewMesh.Clear();
        viewMesh.vertices = vertices;
        viewMesh.triangles = triangles;
        // Recalculate normals for proper lighting
        viewMesh.RecalculateNormals(); 
    }

    // Finds the edge between two view casts
    EdgeInfo FindEdge(ViewCastInfo minViewCast, ViewCastInfo maxViewCast)
    {
        float minAngle = minViewCast.angle;
        float maxAngle = maxViewCast.angle;
        Vector3 minPoint = Vector3.zero;
        Vector3 maxPoint = Vector3.zero;

        for (int i = 0; i < edgeResolveIterations; i++)
        {
            float angle = (minAngle + maxAngle) / 2; // Calculate the midpoint angle
            ViewCastInfo newViewCast = ViewCast(angle); // Perform a view cast at the midpoint

            // Check if the new view cast is similar to the minimum view cast
            bool edgeDstThresholdExceeded = Mathf.Abs(minViewCast.dst - newViewCast.dst) > edgeDstThreshold;
            if (newViewCast.hit == minViewCast.hit && !edgeDstThresholdExceeded)
            {
                minAngle = angle; // Update minAngle
                minPoint = newViewCast.point; // Update minPoint
            }
            else
            {
                maxAngle = angle; // Update maxAngle
                maxPoint = newViewCast.point; // Update maxPoint
            }
        }

        return new EdgeInfo(minPoint, maxPoint);
    }

    // Casts a ray to check for obstacles in the direction of a given angle
    ViewCastInfo ViewCast(float globalAngle)
    {
        Vector3 dir = DirFromAngle(globalAngle, true);
        RaycastHit hit;

        if (Physics.Raycast(transform.position, dir, out hit, viewRadius, obstacleMask))
        {
            return new ViewCastInfo(true, hit.point, hit.distance, globalAngle); // Return hit info
        }
        else
        {
            return new ViewCastInfo(false, transform.position + dir * viewRadius, viewRadius, globalAngle); // Return miss info
        }
    }

    // Converts an angle in degrees to a direction vector
    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.y;
        }
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }

    #region Structs

    public struct ViewCastInfo
    {
        public bool hit;
        public Vector3 point;
        public float dst;
        public float angle;

        public ViewCastInfo(bool _hit, Vector3 _point, float _dst, float _angle)
        {
            hit = _hit;
            point = _point;
            dst = _dst;
            angle = _angle;
        }
    }

    public struct EdgeInfo
    {
        public Vector3 pointA;
        public Vector3 pointB;

        public EdgeInfo(Vector3 _pointA, Vector3 _pointB)
        {
            pointA = _pointA;
            pointB = _pointB;
        }
    }

    #endregion

    #endregion

}
