

using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    //public int damage = 2;          // How much damage this projectile does
    public float lifetime = 2f;      // Destroy after this many seconds
   // public LayerMask playerLayer; // Layer for the player
    private void Start()
    {
      //  Destroy(gameObject, lifetime); // Auto-destroy so it doesn't pile up
    }

    

    private void OnCollisionEnter(Collision collision)
    {
        // Check if we hit the player
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy projectile hit the player!");
            // Get the PlayerHealth component and apply damage
            PlayerHealth playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogWarning("PlayerHealth component not found on the player!");
            }

            if (playerHealth != null)
            {
                playerHealth.TakeDamage();
            }
        }

        // Destroy the projectile on any collision
        //Destroy(gameObject);
    }
}

