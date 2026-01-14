using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // reference to the enemy script to access the TakeDamage function
    private void OnCollisionEnter(Collision collision)
    {
        if ( collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>();
            enemy.TakeDamage(); // deal 2 damage to the enemy
            print("hit " + collision.gameObject.name +  " !");
            // Destroy the bullet on collision with any object 
            Destroy(gameObject); // if it doesn't hit anything the bullet will be destroyed after 3 seconds by the weapon script, if it hits something it will be destroyed immediately
        }
        
    }
}
