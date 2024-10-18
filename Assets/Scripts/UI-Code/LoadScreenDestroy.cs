using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadScreenDestroy : MonoBehaviour
{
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
