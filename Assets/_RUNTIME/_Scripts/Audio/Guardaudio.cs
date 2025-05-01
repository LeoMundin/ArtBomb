using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;

public class Guardaudio : MonoBehaviour
{

    private EventInstance robotMove;


    // Start is called before the first frame update
    private void Start()
    {
        robotMove = AudioManager_.instance.CreateInstance(FMODEvents.instance.robotMove);
        robotMove.start();
    }

}
