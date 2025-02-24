using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolCheckpoint : MonoBehaviour
{
    public Vector2 position;

    private void Awake()
    {
        position = new Vector2(transform.position.x,transform.position.z);
    }
}
