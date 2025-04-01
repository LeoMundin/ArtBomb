using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunOnly : MonoBehaviour
{
    PlayerStateManager pm;

    void Start()
    {
        pm = GetComponent<PlayerStateManager>();
    }

    void Update()
    {
        if (pm.currentState == pm.bombState || pm.currentState == pm.defaceState)
        {
            pm.SwitchState(pm.gunState);
        }
    }
}
