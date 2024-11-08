using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(FieldOfView))]

public class NewBehaviourScript : Editor
{
    /// <summary>
    /// Draws and colours a circle with guide lines and a line 
    /// that points at the player if the player is seen.
    /// </summary>
    private void OnSceneGUI()
    {
        FieldOfView fov = (FieldOfView)target;

        // draws a circle around the enemy making the fov in white
        Handles.color = Color.white;
        Handles.DrawWireArc(fov.transform.position, Vector3.up, Vector3.forward, 360, fov.viewRadius);

        Vector3 viewAngle01 = DirectionFromAngle(fov.transform.eulerAngles.y, -fov.viewAngle / 2);
        Vector3 viewAngle02 = DirectionFromAngle(fov.transform.eulerAngles.y, fov.viewAngle / 2);

        // draws guide lines making the area in the circle for the fov
        Handles.color = Color.red;
        Handles.DrawLine(fov.transform.position, fov.transform.position + viewAngle01 * fov.viewRadius);
        Handles.DrawLine(fov.transform.position, fov.transform.position + viewAngle02 * fov.viewRadius);

        //if (fov.canSeePlayer)
        //{
        //    // draws the line from the enemy to the player when the player is seend
        //    Handles.color = Color.white;
        //    Handles.DrawLine(fov.transform.position, fov.playerRef.transform.position);
        //}
    }

    // finds the veiwing angle to the player
    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees) 
    {
        angleInDegrees += eulerY;
        // this calculates the angle to the player
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
