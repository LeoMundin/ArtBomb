using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardHealth : Health
{

    [SerializeField]private GameObject parent;
    
    private GuardStateManager guardStateManager;

    private void Start()
    {
        guardStateManager = parent.GetComponent<GuardStateManager>();
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);

        guardStateManager.SwitchState(guardStateManager.stunState);

    }

    public override void OnDie()
    {
        base.OnDie();
        Destroy(parent);
    }
}
