using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resume : MonoBehaviour
{
   [SerializeField] private PlayerStateManager pm;

    private void Awake()
    {
        pm = FindFirstObjectByType<PlayerStateManager>();
    }

    public void ResumeTime()
    {
        Time.timeScale = 1; //1 = Default time
        pm.enabled = true;
    }
}
