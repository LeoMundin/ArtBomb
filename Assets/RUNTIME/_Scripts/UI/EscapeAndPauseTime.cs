using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeAndPauseTime : MonoBehaviour
{
    [SerializeField] private float tIME;
    [SerializeField] private GameObject Pause;
    [SerializeField] private PlayerStateManager Statemanager;
    private bool isPaused;

    private void Start()
    {
        isPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isPaused)
        {
            Statemanager.enabled = false;
            Pause.SetActive(true);
            isPaused = true;
            Time.timeScale = tIME;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isPaused)
        {
            Pause.SetActive(false);
            Time.timeScale = 1;
            isPaused = false;
        }
    }
}

