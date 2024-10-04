using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraMoveAndRotateWithCooldown : MonoBehaviour
{

    #region Variables

    [SerializeField] Button selectButton; 
    [SerializeField] Vector3 targetPosition;
    [SerializeField] Vector3 targetRotation; //This gets the position of where you want the camera to go
   
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float rotationSpeed = 5f;
    [SerializeField] float mouseCooldowntime = 2f;
    
    private bool cameraIsMoving = false;

    #endregion

    private void Start()
    {
        // Bruh
        selectButton.onClick.AddListener(OnMoveButtonClicked);
    }

    void OnMoveButtonClicked()
    {

        cameraIsMoving = true;
        StartCoroutine(MouseCooldown());

    }


    /// <summary>
    /// This is due to the fact that more then one button would get the camera stuck i na endless loop of trying to leave
    /// </summary>
    /// <returns></returns>
    private IEnumerator MouseCooldown()
    {
     
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yield return new WaitForSeconds(mouseCooldowntime);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    private void Update()
    {
        if (cameraIsMoving)
        {
            // Moves camera
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // The first one moves the camera this one totes the camera with an added time delay all editable within engine
            Quaternion targetRotationQuaternion = Quaternion.Euler(targetRotation);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotationQuaternion, rotationSpeed * Time.deltaTime);

            // This checks if both position and rotation is set to finished, along with this it also diables and enable diferent privie veriables
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f && Quaternion.Angle(transform.rotation, targetRotationQuaternion) < 0.1f)
            {
                transform.position = targetPosition;
                transform.rotation = targetRotationQuaternion;
                cameraIsMoving = false;
            }
        }
    }
}