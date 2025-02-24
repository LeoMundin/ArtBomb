using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardHealth : Health
{

    [SerializeField]private GameObject parent;
    
    private GuardStateMachine guardStateManager;

    private void Start()
    {
        guardStateManager = parent.GetComponent<GuardStateMachine>();
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);

        //guardStateManager.SwitchState(guardStateManager.stunState);

    }

    public override void OnDie()
    {
        base.OnDie();
        Destroy(parent);
    }
}
