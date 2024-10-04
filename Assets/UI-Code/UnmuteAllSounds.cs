using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// Please See "MuteAllSounds" for quotes and notes !!!!
/// </summary>
public class UnmuteAllSounds : MonoBehaviour
{
    [SerializeField] Button button;

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(UnmuteSounds);
        }
    }

    public void UnmuteSounds()
    {
        AudioListener.volume = 1f;
        Debug.Log("Unmuted (: ");
    }
}
