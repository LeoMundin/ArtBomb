using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.LookDev;
using UnityEngine;

public class musicControler : MonoBehaviour
{
    public EventInstance robotChase;
    [SerializeField] bool menuActive;
    //[SerializeField] bool generalAudio;
    public EventInstance levelMusic;

    //Used to track if multiple robots start chasing the player
    private int robotsChasing = 0;

    public void Start()
    {
        levelMusic = AudioManager_.instance.CreateInstance(FMODEvents.instance.levelMusic);
        robotChase = AudioManager_.instance.CreateInstance(FMODEvents.instance.robotChase);

        if (menuActive == true)
        {
            AudioManager_.instance.PlayOneShot(FMODEvents.instance.mainMenu, gameObject.transform.position);
        }
        else
        {
            levelMusic.start();
        }
    }

    public void playGuardChase()
    {
        robotsChasing++;
        PLAYBACK_STATE playbackstate;
        robotChase.getPlaybackState(out playbackstate);
        if (playbackstate.Equals(PLAYBACK_STATE.STOPPED))
        {
            levelMusic.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            Debug.Log("Stop level music");
            robotChase.start();
        }
    }

    public void stopGuardChase() 
    {  
        robotsChasing--;
        robotsChasing--;
        if (robotsChasing == 0)
        {
            robotChase.stop(STOP_MODE.IMMEDIATE);
            //levelMusic.setVolume(0);
        }
    }
}
