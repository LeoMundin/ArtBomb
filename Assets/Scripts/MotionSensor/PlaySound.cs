using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySound : MonoBehaviour
{
    [SerializeField] AudioSource detectedSound;

    void Start()
    {
        detectedSound = GetComponent<AudioSource>();
    }

    public void PlayDetectedSound()
    {
        detectedSound.Play();
        Debug.Log("Sound Played");
    }

}
