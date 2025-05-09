using UnityEngine;

public class Bomb_Smoke : Bomb
{

    [SerializeField] private float _smokeRadius = 5f;
    [SerializeField] private GameObject _smokeEffect;

    public override void Expload()
    {

        var smokeEffect = Instantiate(_smokeEffect, transform.position, Quaternion.identity);
        smokeEffect.transform.parent = this.transform;

        SphereCollider bombRadius = this.gameObject.AddComponent<SphereCollider>();
        bombRadius.radius = _smokeRadius;
        bombRadius.isTrigger = true;

        AudioManager_.instance.PlayOneShot(FMODEvents.instance.BombExplode, gameObject.transform.position);

    }

    public void OnTriggerEnter(Collider other)
    {

       
        if (other != null && other.gameObject.GetComponent<GuardHealth>())
        {
            other.gameObject.GetComponent<GuardHealth>().TakeDamage(1);
            
            //The take damage function switches to stun state already, making the following lines redundant:
            //GuardStateMachine gsm = other.gameObject.GetComponentInParent<GuardStateMachine>();
            //gsm.SwitchState(GuardStateMachine.EGuardStateKey.Stun);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _smokeRadius);
    }
}
