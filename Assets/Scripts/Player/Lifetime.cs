using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lifetime : MonoBehaviour
{
    //This script goes on the spray can paint effect prefab because I couldn't figure out how to instantiate it with a limited lifetime and this was the quickest solution
    //Also putting this on the loading screen because it functions the same way
    private void Start()
    {
        StartCoroutine(RealTimeDelay());
    }

    IEnumerator RealTimeDelay()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        Destroy(gameObject);
    }
}
