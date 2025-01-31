using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KillPlayer : MonoBehaviour
{

    public void KillThePlayer() //Moved from field of view script to increase reusability of code
    {
        StartCoroutine(DeathDelay());
        Debug.Log("die");
    }

    IEnumerator DeathDelay()
    {
        yield return new WaitForSeconds(0.7f);
        SceneManager.LoadScene("DEATH_SCENE");
    }

}
