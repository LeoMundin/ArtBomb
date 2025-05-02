using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using UnityEngine.Rendering;
using FMODUnity;


[RequireComponent(typeof(StudioEventEmitter))]
public class Guardaudio : MonoBehaviour
{
    private StudioEventEmitter emitter;
    // Start is called before the first frame update
    private void Start()
    {
        emitter = AudioManager_.instance.InitializeEventEmitter(FMODEvents.instance.robotMove, this.gameObject);
        emitter.Play();
    }

}
