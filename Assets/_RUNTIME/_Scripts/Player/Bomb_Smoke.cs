using UnityEngine;
using UnityEngine.Rendering;

public class Bomb_Smoke : Bomb
{

    [SerializeField] private float _smokeRadius = 5f;
    [SerializeField] private GameObject _smokeEffect;

    private void Awake()
    {
        this.rangeIndicatorScale = _smokeRadius/2;
    }

    public override void Expload()
    {

        var smokeEffect = Instantiate(_smokeEffect, transform.position, Quaternion.identity);
        smokeEffect.transform.parent = this.transform;

        SphereCollider bombRadius = this.gameObject.AddComponent<SphereCollider>();
        bombRadius.radius = _smokeRadius;
        bombRadius.isTrigger = true;

        AudioManager_.instance.PlayOneShot(FMODEvents.instance.BombExplode, gameObject.transform.position);

        Destroy(this.activeRangeIndicator);

    }

    public void OnTriggerEnter(Collider other)
    {

       
        if (other != null && other.gameObject.GetComponent<GuardHealth>())
        {
            other.gameObject.GetComponent<GuardHealth>().TakeDamage(1);
           
        }
        else if (other != null && other.gameObject.GetComponent<SecurityCamHealth>())
        {
            other.gameObject.GetComponent<SecurityCamHealth>().cameraStun();
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _smokeRadius);
    }
}
