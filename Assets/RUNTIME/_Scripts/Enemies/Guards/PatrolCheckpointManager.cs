using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolCheckpointManager : MonoBehaviour 
{

    public List<PatrolCheckpoint> patrolCheckpoints;

    public void Awake()
    {
        foreach (PatrolCheckpoint checkpoint in gameObject.transform)
        {
            patrolCheckpoints.Add(checkpoint);
        }
    }
  
}
