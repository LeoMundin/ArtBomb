using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; //Used for collecting exturnal data on buttons

public class MuteAllSounds : MonoBehaviour
{

    [SerializeField] Button button; //this gets the current selected button its privite leo

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(MuteSounds); //gets unity audio listener (its attached to camera)
        }
    }

    public void MuteSounds()
    {
        AudioListener.volume = 0f; //"mute Sounds" Mutes the audio listener
        Debug.Log("Muted ):");
    }

}
