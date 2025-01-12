using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardHealth : Health
{

    [SerializeField]private GameObject parent;

    public override void OnDie()
    {
        base.OnDie();
        Destroy(parent);
    }
}
