using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Flashbang : MonoBehaviour
{
    [SerializeField] Image flashbangEffect;
    Color lerpedColor;


    void Start()
    {

    }

    private void Update()
    {
        lerpedColor = Color.Lerp(new Color(1, 1, 1, 0), new Color(1, 1, 1, 1), Time.deltaTime * 100f);
        flashbangEffect.color = lerpedColor;
    }
}
