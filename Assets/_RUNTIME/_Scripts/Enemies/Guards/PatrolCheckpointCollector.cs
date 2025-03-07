using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

/// <summary>
/// Collates all child objects in the hierachy, into a queue of points which can be used for navigation in the guard patrol state.
/// </summary>
public class PatrolCheckpointCollector : MonoBehaviour 
{

    public Queue<Vector3> patrolCheckpoints { get; private set; } = new Queue<Vector3>();

    public void Awake()
    {

        foreach (Transform checkpoint in gameObject.transform)
        {
            patrolCheckpoints.Enqueue(checkpoint.position);
        }

        Assert.IsNotNull(patrolCheckpoints,string.Format("No checkpoints allocated to {0}", this.name));

    }
  
}
