using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuardHealth : Health
{

    [SerializeField]private GameObject rootObject;
    [SerializeField]private GuardStateContext stateContext;


    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.robotHit, gameObject.transform.position);

        stateContext.animatorController.TriggerHit();

        stateContext.stateMachine.SwitchState(GuardStateMachine.EGuardStateKey.Stun);

    }

    public override void OnDie()
    {
        base.OnDie();
        Destroy(rootObject);
    }
}
