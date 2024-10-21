using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamScanState : BaseState
{


    [Header("Scan")]
    public Animator _securityCamAnimatior;

    private void Awake()
    {
        _securityCamAnimatior = GetComponent<Animator>();
    }

    public override void EnterState(StateManager manager)
    {
        
    }

    public override void UpdateState(StateManager manager)
    {
        Debug.Log("Scanning");
        _securityCamAnimatior.SetBool("Trigger", true);
        StartCoroutine(StopAnimator(manager));

       
    }

    IEnumerator StopAnimator(StateManager manager)
    {
        yield return new WaitForSeconds(1);
        _securityCamAnimatior.SetBool("Trigger", false);
        manager.PassTurn();
        StopAllCoroutines();
    }

}
