using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GraphicsControl : MonoBehaviour
{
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
}