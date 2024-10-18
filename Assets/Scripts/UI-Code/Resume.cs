using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resume : MonoBehaviour
{
    [SerializeField] private PlayerStateManager reanable;
   public void ResumeTime()
    {
        Time.timeScale = 1;
        reanable.enabled = true;
    }
}
