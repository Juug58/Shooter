using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    public float health = 50f;
    
    void Die()
    {
        Destroy(gameObject);
    }
    public void TakeDamage(float amount)
    {
        health -= amount;   
        if(health <= 0)
        {
            Die();
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
