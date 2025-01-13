using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resume : MonoBehaviour
{
   [SerializeField] private PlayerStateManager StateManager;
   public void ResumeTime()
    {
        Time.timeScale = 1; //1 = Defualt time
        StateManager.enabled = true;
    }
}
