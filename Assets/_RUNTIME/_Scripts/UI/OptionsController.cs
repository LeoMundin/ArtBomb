using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OptionsController : MonoBehaviour
{
    #region Graphics
    public void HighQuality()
    {
        QualitySettings.SetQualityLevel(2);
        Debug.Log(QualitySettings.GetQualityLevel());
    }

    public void MediumQuality()
    {
        QualitySettings.SetQualityLevel(1);
        Debug.Log(QualitySettings.GetQualityLevel());
    }

    public void LowQuality()
    {
        QualitySettings.SetQualityLevel(0);
        Debug.Log(QualitySettings.GetQualityLevel());
    }
    #endregion

    #region Volume
    //0 = Muted | 1 = Unmuted
    public void MuteSounds()
    {
        AudioListener.volume = 0f;
    }

    public void UnmuteSounds()
    {
        AudioListener.volume = 1f;
    }
    #endregion
}