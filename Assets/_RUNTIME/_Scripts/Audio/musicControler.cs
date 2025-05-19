using FMOD.Studio;
using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public class musicControler : MonoBehaviour
{
    public EventInstance robotChase;
    [SerializeField] int sceneID;
    //[SerializeField] bool generalAudio;
    public EventInstance levelMusic;
    public EventInstance tutorialAudio;
    public EventInstance mainMenu;


    //Used to track if multiple robots start chasing the player
    private int robotsChasing = 0;

    public void Start()
    {
        levelMusic = AudioManager_.instance.CreateInstance(FMODEvents.instance.levelMusic);
        robotChase = AudioManager_.instance.CreateInstance(FMODEvents.instance.robotChase);
        tutorialAudio = AudioManager_.instance.CreateInstance(FMODEvents.instance.tutorialAudio);
        mainMenu = AudioManager_.instance.CreateInstance(FMODEvents.instance.mainMenu);

        switch (sceneID)
        { 
            case 0:
                levelMusic.stop(STOP_MODE.IMMEDIATE);
                tutorialAudio.stop(STOP_MODE.IMMEDIATE);
                mainMenu.start();
                break;
            case 1:
                mainMenu.stop(STOP_MODE.IMMEDIATE);
                tutorialAudio.stop(STOP_MODE.IMMEDIATE);
                levelMusic.start();
                break;
            case 2:
                mainMenu.stop(STOP_MODE.IMMEDIATE);
                levelMusic.stop(STOP_MODE.IMMEDIATE);
                tutorialAudio.start();
                break;
            case 3:
                break;

        }
       

    }

    public void playClick()
    {
        AudioManager_.instance.PlayOneShot(FMODEvents.instance.Button, gameObject.transform.position);
    }

    public void playGuardChase()
    {
        robotsChasing++;
        Debug.Log(robotsChasing);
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
        Debug.Log(robotsChasing);
        if (robotsChasing == 0)
        {
            robotChase.stop(STOP_MODE.IMMEDIATE);
            levelMusic.start();
            //levelMusic.setVolume(0);
        }
    }
}
