using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Cinemachine.Utility;
using UnityEngine.EventSystems;


public class PlayerDefaceState : PlayerBaseState
{
    #region Variables

    private PlayerStateManager pm;
    private bool currentlyPaintingDefacableObject;
    private Text sprayReloadText;

    private Transform highlightObject;
    private int highlightObjectOriginalLayer;

    [Header("Defacing settings")]
    private LayerMask defaceableLayer;
    private ParticleSystem sprayEffect;
    private float sprayRadius;
    private float coolDownTime = 2.7f;
    private float sprayDamage;
    private FOVDetection sprayFOVVisual;
    private GameObject Fovgameobject;
    private Image sprayIcon;
    private PlayerMovement movement;
    private LookAtMouse lookToMouse;

    #endregion

    /// <summary>
    /// Hugh is commenting This is the entrance state.
    /// Minimal but valid comments - Leo (Lord and master of the code base)
    /// </summary>
    public override void EnterState(PlayerStateManager manager)
    {
        pm = manager;

        // Store references to variables on the state manager 
        // THIS IF FOR READABILITY NOT FUNCTIONALITY
        defaceableLayer = pm._defaceableLayer;
        sprayEffect = pm._sprayEffect;
        sprayRadius = pm._sprayRadius;
        sprayDamage = pm._sprayDamage;
        sprayFOVVisual = pm.sprayFOVRangeVisual;
        Fovgameobject = pm._fovGameobject;
        sprayIcon = pm.sprayIconUI;
        movement = pm.movement;
        lookToMouse = pm.lookToMouse;
        sprayReloadText = pm._sprayReloadTextUI;

        sprayFOVVisual.enabled = true;
        Fovgameobject.SetActive(true);

        pm.animatorController.SetSprayEquippedCondition(true);

        Cursor.SetCursor(pm._sprayCanCursorTexture, Vector2.zero, CursorMode.Auto);

    }   

    public override void UpdateState(PlayerStateManager manager)
    {

        // Enable rattle can cursor icon.
        pm._sprayCanImage.enabled = true;
        Vector3 cursorPos = Input.mousePosition;
        pm._sprayCanImage.transform.position = new Vector2(cursorPos.x + 36, cursorPos.y - 32);


        EnableOutline();

        OnSpray();

    }



    public override void ExitState(PlayerStateManager manager)
    {

        ResetOutline();

        sprayFOVVisual.enabled = false;
        Fovgameobject.SetActive(false);

        // disables cursor icon
        pm._sprayCanImage.enabled = false;

        // Disable animation
        pm.animatorController.SetSprayEquippedCondition(false);

        pm.input.Player.DefaceReload.performed -= ctx => Reload();
        enableSpray.enabled = false;
        Fovgameobject.SetActive(false);
        Cursor.SetCursor(pm._defaultCursor, Vector2.zero, CursorMode.Auto);
    }

    private void ResetOutline()
    {
        // Reset the outlined object If its not null
        if (highlightObject != null)
        {
            highlightObject.gameObject.layer = highlightObjectOriginalLayer;
            highlightObject = null;
        }
    }

    private void EnableOutline()
    {

        ResetOutline();

        // Read mouse input and create a ray from the mouses position on screen.
        Vector2 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        // Check that the selected object is "Defaceable", in range and that the spray has not already been used
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, defaceableLayer) && !pm._sprayUsed)
        {

            // Save references to the highlighted object
            highlightObject = hit.transform;
            highlightObjectOriginalLayer = highlightObject.gameObject.layer;


            // if the layer is equal to the defaceable layers
            if(highlightObject.gameObject.layer == 17 | highlightObject.gameObject.layer == 11)
            {
                // Sets object Layer to the outline layer
                highlightObject.gameObject.layer = 20;
            }

        }
        else
        {
            highlightObject = null;
        }

    }


    void OnSpray()
    {

        // Read mouse input and create a ray from the mouses position on screen.
        Vector2 mousePos = pm.input.Player.Cursor.ReadValue<Vector2>();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        
        // Check that the selected object is "Defaceable", in range and that the spray has not already been used
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, defaceableLayer) && pm.input.Player.Select.IsPressed() && Physics.CheckSphere(pm.transform.position, sprayRadius, defaceableLayer) && !pm._sprayUsed)
        {



            // Get the defaceable objects health component if it has one and deface that object
            Health defacableTargetHealth = hit.collider.GetComponent<Health>();
            if (defacableTargetHealth != null)
            {
                PaintDefacableObject(defacableTargetHealth);
            }

        }
    }


    public void PaintDefacableObject(Health defacableSurfaceHealth)
    {

        if (currentlyPaintingDefacableObject) return;

        // Stop player movement and turn to face the defaceable object
        movement.enabled = false;
        lookToMouse.enabled = false;
        pm.transform.LookAt(defacableSurfaceHealth.transform.position);


        // Play animation, particle effect and audio
        pm.animatorController.TriggerSpray();
        sprayEffect.Play();
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.SprayCan, pm.transform.position);

        // Deal damage to surface and apply 
        defacableSurfaceHealth.TakeDamage(sprayDamage);
        pm.StartCoroutine(PaintingObject());

        



    }


    IEnumerator PaintingObject()
    {

        currentlyPaintingDefacableObject = true;

        yield return new WaitForSeconds(coolDownTime);

        sprayEffect.Stop();
        movement.enabled = true;
        lookToMouse.enabled = true;

        // Set conditions for having sprayed an object
        sprayReloadText.text = "Mash 'R' to reload";
        sprayIcon.fillAmount = 0;
        pm._sprayUsed = true;

        currentlyPaintingDefacableObject = false;

    }


}
