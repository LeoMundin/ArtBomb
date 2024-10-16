using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class EnableUIElement : MonoBehaviour
{

    [SerializeField] private GameObject uIElement;
    [SerializeField] private float stop;
    [SerializeField] private PlayerStateManager stateManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Loaded UI");
            uIElement.SetActive(true);
            Time.timeScale = stop;
            stateManager.enabled =false;
            Destroy(gameObject);


        }
    }
}
