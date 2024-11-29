using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float currentHealth { get; private set; }
    [SerializeField] private float maxHealth = 5f;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            OnDie();
        }
    }

    public virtual void OnDie() 
    { 
        Debug.Log(string.Format("{0} has died!", gameObject.name));
    }

}
