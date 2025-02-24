using UnityEngine;

public class Bomb_Smoke : Bomb
{

    [SerializeField] private float _smokeRadius = 5f;
    [SerializeField] private GameObject _smokeEffect;

    public override void Expload()
    {
        Debug.Log("Instantiate");

        var smokeEffect = Instantiate(_smokeEffect, transform.position, Quaternion.identity);
        smokeEffect.transform.parent = this.transform;

        SphereCollider bombRadius = this.gameObject.AddComponent<SphereCollider>();
        bombRadius.radius = _smokeRadius;
        bombRadius.isTrigger = true;

        SphereCollider interiorBombRadius = this.gameObject.AddComponent<SphereCollider>();
        interiorBombRadius.radius = _smokeRadius/4;

        //AudioSource smokeAudio = GetComponent<AudioSource>();
        //smokeAudio.Play();
        SoundManager.Playsound(SoundType.BombExplode);
    }

    public void OnTriggerEnter(Collider other)
    {

       
        if (other != null && other.gameObject.GetComponent<GuardHealth>())
        {
            //other.gameObject.GetComponent<GuardHealth>().TakeDamage(1);
            GuardStateMachine gsm = other.gameObject.GetComponentInParent<GuardStateMachine>();
            //gsm.SwitchState(gsm.stunState);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _smokeRadius);
    }
}
