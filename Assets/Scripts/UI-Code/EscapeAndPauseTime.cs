using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EscapeAndPauseTime : MonoBehaviour
{
    [SerializeField] private float tIME;
    [SerializeField] private GameObject Pause;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause.SetActive(true);
            Time.timeScale = tIME;
        }
        
    }
}
