using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.UI;

public class AudioManager_ : MonoBehaviour
{

    private List<EventInstance> eventInstances;
    private List<StudioEventEmitter> eventEmitters;
    [SerializeField] private Slider AudioSlider;
    private Bus MasterBus;

    public static AudioManager_ instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("More than one Audio Manager found.");
        }

        MasterBus = RuntimeManager.GetBus("bus:/");

        instance = this;

        eventInstances = new List<EventInstance>();
        eventEmitters = new List<StudioEventEmitter>();

    }

    private void Update()
    {
        MasterBus.setVolume(AudioSlider.value);
    }


    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    { 
        RuntimeManager.PlayOneShot(sound, worldPos);
    }


    public EventInstance CreateInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstances.Add(eventInstance);
        return eventInstance;
    }

    public StudioEventEmitter InitializeEventEmitter(EventReference eventReference, GameObject emitterGameObject)
    {
        StudioEventEmitter emitter = emitterGameObject.GetComponent<StudioEventEmitter>();
        emitter.EventReference = eventReference;
        eventEmitters.Add(emitter);
        return emitter;
    }
    //private void CleanUp()
    //{
    //    // stop and release any created instances
    //    foreach (EventInstance eventInstance in eventInstances)
    //    {
    //        eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    //        eventInstance.release();
    //    }
    //    foreach (StudioEventEmitter emitter in eventEmitters)
    //    {
    //        emitter.Stop();
    //    }
    //}

    //private void OnDestroy()
    //{
    //    CleanUp();
    //}

}
