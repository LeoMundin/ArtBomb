using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaceOnly : MonoBehaviour
{
    PlayerStateManager pm;

    void Start()
    {
        pm = GetComponent<PlayerStateManager>();
    }

    void Update()
    {
        if (pm.currentState == pm.bombState || pm.currentState == pm.gunState)
        {
            pm.SwitchState(pm.defaceState);
        }
    }
}
