using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider))]
public class TutorialTrigger : MonoBehaviour
{
    
    private float stopTime = 1e-05f; // Basically a super slow time

    [SerializeField] private GameObject _uiElement;


    private void Awake()
    {
        if (_uiElement == null)
        {
            Debug.LogError(string.Format("UI Element not assigned to {0} please assign one.",this.gameObject.name));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Loaded UI");
            _uiElement.SetActive(true);
            Time.timeScale = stopTime;

            PlayerSingleton.Instance.gameObject.GetComponent<PlayerStateManager>().enabled = false;


            Destroy(gameObject);
        }
    }
}
