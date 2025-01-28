using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : Health
{

    [SerializeField] private string deathSceneName = "DEATH_SCENE";

    public override void OnDie()
    {
        base.OnDie();

        SceneManager.LoadScene(deathSceneName);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);


    }
}
