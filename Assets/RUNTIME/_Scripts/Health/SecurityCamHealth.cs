using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamHealth : Health{

    [SerializeField] private string CAM_DISABLED_TAG = "CamDisabled";

    public override void OnDie()
    {
        base.OnDie();
        gameObject.tag = CAM_DISABLED_TAG;
        Destroy(gameObject);
    }

}
