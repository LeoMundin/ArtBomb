using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeAndPauseTime : MonoBehaviour
{
    [SerializeField] private float tIME;
    [SerializeField] private GameObject Pause;
    [SerializeField] private PlayerStateManager pm;
    private bool isPaused;

    private void Start()
    {
        isPaused = false;
        pm = FindFirstObjectByType<PlayerStateManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isPaused)
        {
            pm.enabled = false;
            Pause.SetActive(true);
            isPaused = true;
            Time.timeScale = tIME;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isPaused)
        {
            Pause.SetActive(false);
            Time.timeScale = 1;
            isPaused = false;
            pm.enabled = true;
        }
    }
}

