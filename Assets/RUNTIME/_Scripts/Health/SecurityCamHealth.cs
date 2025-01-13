using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamHealth : Health{


    public override void OnDie()
    {
        base.OnDie();
        Destroy(gameObject);
    }

}
