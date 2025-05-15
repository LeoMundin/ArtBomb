using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter))]
public class FOVRenderer : MonoBehaviour
{

    #region Variables

    public float coneRadius = 6f;
    [Range(0, 360)] public float coneAngle = 90f; 
    public LayerMask obstacleLayer;

    private float meshResolution = 1f; // Number of rays cast per degree.
    private float edgeDstThreshold = 0.5f;
    private int edgeResolveIterations = 4;

    private MeshFilter meshFilter;
    private Mesh coneMesh;

    [ColorUsageAttribute(true, true)]
    public Color fovConeActiveColour;

    [ColorUsageAttribute(true, true)]
    public Color fovConeInactiveColour;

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


    private void Awake()
    {

        meshFilter = GetComponent<MeshFilter>();

        // Initialize the view mesh and assign it to the mesh filter
        coneMesh = new Mesh();
        coneMesh.name = "View Mesh";
        meshFilter.mesh = coneMesh;

    }

    private void LateUpdate()
    {
        DrawFOV();
    }

    void DrawFOV()
    {
        int stepCount = Mathf.RoundToInt(coneAngle * meshResolution); // Calculate number of steps based on the angle
        float stepAngleSize = coneAngle / stepCount; // Angle size for each step
        List<Vector3> viewPoints = new List<Vector3>(); // List to store calculated view points
        ViewCastInfo oldViewCast = new ViewCastInfo(); // Store previous view cast info

        for (int i = 0; i <= stepCount; i++)
        {
            float angle = transform.eulerAngles.y - coneAngle / 2 + stepAngleSize * i; // Calculate the current angle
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
        coneMesh.Clear();
        coneMesh.vertices = vertices;
        coneMesh.triangles = triangles;
        // Recalculate normals for proper lighting
        coneMesh.RecalculateNormals();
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

        if (Physics.Raycast(transform.position, dir, out hit, coneRadius, obstacleLayer))
        {
            return new ViewCastInfo(true, hit.point, hit.distance, globalAngle); // Return hit info
        }
        else
        {
            return new ViewCastInfo(false, transform.position + dir * coneRadius, coneRadius, globalAngle); // Return miss info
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

}
