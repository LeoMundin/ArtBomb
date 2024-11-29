using UnityEngine;

public class Bomb_Smoke : Bomb
{

    private SphereCollider smokeCollider;
    [SerializeField] private float _smokeRadius = 5f;

    public override void Expload()
    {
        SphereCollider bombRadius = this.gameObject.AddComponent<SphereCollider>();
        bombRadius.radius = _smokeRadius;
    }


    void OnDrawGizmosSelected()
    {
        if (smokeCollider != null)
        {
            // Draw a yellow sphere at the transform's position
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, _smokeRadius);
        }
    }
}
