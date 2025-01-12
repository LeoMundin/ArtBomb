using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; //Used for collecting external data on buttons

public class MuteAllSounds : MonoBehaviour
{

    public void MuteSounds()
    {
        AudioListener.volume = 0f; //0 = Muted | 1 = Unmuted
        //Debug.Log("Muted ):");
    }

    public void UnmuteSounds()
    {
        AudioListener.volume = 1f;
        //Debug.Log("Unmuted (: ");
    }

}
