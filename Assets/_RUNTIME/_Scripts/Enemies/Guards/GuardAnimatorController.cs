using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class GuardAnimatorController : MonoBehaviour
{

    #region Variables

    [HideInInspector] public Animator anim;

    [SerializeField] private string INVESTIGATE_TRIGGER = "Investigate";
    [HideInInspector] public bool investigatingFlag;

    [SerializeField] private string HIT_TRIGGER = "Hit";

    [SerializeField] private string HOSTILE_BOOL = "Hostile";

    [SerializeField] private string ATTACKING_BOOL = "Attacking";

    [SerializeField] private string STUNNED_BOOL = "Stunned";

    #endregion

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }


    #region Investigation

    public void TriggerInvestigate()
    {
        anim.SetTrigger(INVESTIGATE_TRIGGER);
        StartCoroutine(InvestigateCooldown());
    }

    /// <summary>
    /// Cooldown inbetween each investigation
    /// </summary>
    IEnumerator InvestigateCooldown()
    {
        
        investigatingFlag = true;

        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).normalizedTime);

        investigatingFlag = false;

    }

    #endregion


    public void TriggerHit()
    {
        anim.SetTrigger(HIT_TRIGGER);
    }


    public void SetHostileCondition(bool state)
    {
        anim.SetBool(HOSTILE_BOOL, state);
    }


    public void SetAttackingCondition(bool state)
    {
        anim.SetBool(ATTACKING_BOOL, state);
    }

    public void SetStunnedCondition(bool state)
    {
        anim.SetBool(STUNNED_BOOL,state);
    }

}
