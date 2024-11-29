using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardHealth : Health
{
    public override void OnDie()
    {
        base.OnDie();
        Destroy(gameObject);
    }
}
