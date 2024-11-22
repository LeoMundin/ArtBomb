using Mono.Cecil.Cil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;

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
            //Add in projectile that travels towards hit.point
            GameObject bullet = GameObject.Instantiate(pm._bulletPrefab, pm._playerTransform);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            bullet.transform.position = pm._playerTransform.position;
            rb.velocity = hit.point * pm._bulletSpeed;
            //bullet.transform.Translate(hit.point);

            CheckDefaceable();
            //GameObject.Destroy(bullet);
        }
    }

    public override void ExitState(PlayerStateManager manager)
    {
        pm._gunLineRenderer.enabled = false;
    }

    //Checks if the shot hits an object that can be destroyed and destroys it
    private void CheckDefaceable()
    {
        if(Physics.Raycast(ray, out hit, Mathf.Infinity, pm._defaceableLayer))
        {
            Object.Destroy(hit.collider.gameObject);
        }
    }
}