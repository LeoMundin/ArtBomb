using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource mainMenuMusic;
    [SerializeField] AudioSource inLevelMusic;

    [SerializeField] AudioSource[] AudioSourceList;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);

        //Gets all the audio sources on the audio manager game object
        AudioSourceList = this.gameObject.GetComponents<AudioSource>();
        //Goes in order of the components on the audio manager so 0 will be at the top
        mainMenuMusic = AudioSourceList[0];
        inLevelMusic = AudioSourceList[1];

        mainMenuMusic.Play();
    }

    //These three functions are currently unused and could be optimised, I'll look into it when we start implementing audio
    public void StopPlayingMenuMusic() 
    {
        mainMenuMusic.Stop();
    }

    public void StartPlayingLevelMusic()
    {
        inLevelMusic.Play();
    }

    public void StopPlayingLevelMusic()
    {
        inLevelMusic.Stop();
    }
}
