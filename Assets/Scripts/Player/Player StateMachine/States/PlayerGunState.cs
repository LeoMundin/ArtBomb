using Cinemachine.Utility;
using UnityEngine;

public class PlayerGunState : PlayerBaseState
{
    #region Variables

    // put variables that need to be accessed from the inspector on the player state manager and store a refernence to that in here
    private PlayerStateManager pm;
    private Ray ray;
    private RaycastHit hit;
    #endregion

    public override void EnterState(PlayerStateManager manager)
    {
        pm = manager;
        pm._gunLineRenderer.enabled = true;
    }

    public override void UpdateState(PlayerStateManager manager)
    {
        //Casts a ray to the current mouse position
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(ray, out hit);
        
        //Sets the start of the line renderer to the player position and the end to the cursor position
        pm._gunLineRenderer.SetPosition(0, pm._playerTransform.position);
        pm._gunLineRenderer.SetPosition(1, hit.point);

        if(Input.GetMouseButtonDown(0))
        {
            Shoot();
            //CheckDefaceable();
        }
    }

    private void Shoot()
    {
        //Instantiate projectile that travels towards hit.point
        GameObject bullet = GameObject.Instantiate(pm._bulletPrefab, pm._bulletSpawn.position, pm._bulletSpawn.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(pm._bulletSpawn.forward * pm._bulletSpeed, ForceMode.Impulse);
    }

    public override void ExitState(PlayerStateManager manager)
    {
        pm._gunLineRenderer.enabled = false;
    }

    //Checks if the shot hits an object that can be destroyed and destroys it
    //private void CheckDefaceable()
    //{
    //    if(Physics.Raycast(ray, out hit, Mathf.Infinity, pm._defaceableLayer))
    //    {
    //        Object.Destroy(hit.collider.gameObject);
    //    }
    //}
}