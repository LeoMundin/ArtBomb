using Cinemachine.Utility;
using System.Collections;
using UnityEngine;


public class PlayerGunState : PlayerBaseState
{

    #region Variables

    // put variables that need to be accessed from the inspector on the player state manager and store a refernence to that in here
    private PlayerStateManager pm;
    private Ray ray;
    private RaycastHit hit;
    private LayerMask mask;

    #endregion

    public override void EnterState(PlayerStateManager manager)
    {
        pm = manager;
        pm._gunLineRenderer.enabled = true;
        pm._shootCooldown = false;
        pm._ammoCountTextUI.enabled = true;
        pm._ammoCountTextUI.text = pm._ammoCount.ToString();
        
        mask = LayerMask.GetMask("Floor");

        pm.animatorController.SetGunEquipedCondition(true);

    }

    public override void UpdateState(PlayerStateManager manager)
    {
        pm._gunImage.enabled = true;
        Vector3 cursorPos = Input.mousePosition;
        pm._gunImage.transform.position = new Vector2(cursorPos.x + 36, cursorPos.y - 32);
        //Casts a ray to the current mouse position
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(ray, out hit, mask);
        
        //Sets the start of the line renderer to the player position and the end to the cursor position
        pm._gunLineRenderer.SetPosition(0, pm._playerTransform.position);
        pm._gunLineRenderer.SetPosition(1, new Vector3(hit.point.x, pm._playerTransform.position.y, hit.point.z));

        if(pm.input.Player.Fire.WasReleasedThisFrame() && !pm._shootCooldown && pm._ammoCount > 0)
        {
            pm._shootCooldown = true;
            Shoot();
            SoundManager.Playsound(SoundType.GunFire);
            pm._ammoCountTextUI.text = pm._ammoCount.ToString();
            pm.EngageCooldown();
        }
        else if (pm.input.Player.Fire.WasReleasedThisFrame() && pm._ammoCount <= 0)
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.NoAmmo, pm.transform.position);
        }

    }

    private void Shoot()
    {

        pm.animatorController.TriggerShoot();

        //Instantiate projectile that travels towards hit.point
        GameObject bullet = GameObject.Instantiate(pm._bulletPrefab, pm._bulletSpawn.position, pm._bulletSpawn.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(pm._bulletSpawn.forward * pm._bulletSpeed, ForceMode.Impulse);
        pm._ammoCount -= 1;
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.gun_fire, pm.transform.position);
        //pm.gunSound = event:/gun_fire;
        //SoundManager.Playsound(SoundType.GunFire);

    }

    public override void ExitState(PlayerStateManager manager)
    {

        pm.animatorController.SetGunEquipedCondition(false);

        //Disable line renderer when not in use
        pm._gunLineRenderer.enabled = false;
        pm._ammoCountTextUI.enabled = false;
        pm._gunImage.enabled = false;   
    }

    
}