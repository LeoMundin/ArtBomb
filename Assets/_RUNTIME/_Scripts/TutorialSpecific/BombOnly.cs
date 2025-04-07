using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombOnly : MonoBehaviour
{
    PlayerStateManager pm;

    void Start()
    {
        pm = GetComponent<PlayerStateManager>();
    }

    void Update()
    {
        if (pm.currentState == pm.gunState || pm.currentState == pm.defaceState)
        {
            pm.SwitchState(pm.bombState);
        }
    }
}
