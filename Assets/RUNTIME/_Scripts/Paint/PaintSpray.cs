using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintSpray : PaintLauncher
{

    private Ray forwardRay;
    private bool playing = false;

    private void Update()
    {
        if (playing) 
        {
            forwardRay = new Ray(transform.position, transform.forward);

            FireParticle(forwardRay);
            Debug.Log("Firing");
        }
        
    }

    public void Play()
    {
        playing = true;
    }

    public void Stop()
    {
        playing=false;
    }
}
