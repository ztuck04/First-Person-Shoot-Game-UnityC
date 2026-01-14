using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")] // forces a header in the inspector
    public int MaxHealth = 10;
    public int currentHealth;
    public Slider healthSlider;
    public bool isDead = false;
    //private Vector3 spawnPoint;
    public Spawner spawner;  // assigned in Spawner script

    public int enemyType; // assigned in Spawner script; 1, 2, or 3 for different patrol routes

    private Camera mainCamera;
   


    private void Start()
    {
        mainCamera = Camera.main;
        healthSlider = GetComponentInChildren<Slider>(); // canvas is a child of enemy body which is where this script is attached
        //enemyMovement = GetComponent<EnemyMovement>();
        currentHealth = MaxHealth;
       

        if (healthSlider)
        {
            healthSlider.maxValue = MaxHealth;
            healthSlider.value = currentHealth;
        }

    }

    
    void Update()
    {
        if (mainCamera == null) return;

        Vector3 lookDirection = mainCamera.transform.position - healthSlider.transform.position; // Direction from health bar to camera
        lookDirection.y = 0; // Keep the health bar upright
        //look rotation is the forward direction of the object
        healthSlider.transform.rotation = Quaternion.LookRotation(lookDirection); // Rotate to face the camera
    }

    public void TakeDamage()
    {
        if (isDead) return;

        currentHealth -= 2; // Each hit reduces health by 2

        healthSlider.value = currentHealth;

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Enemy died!");
        AudioManager.instance.PlayEnemyDeath();

        GameManager.instance.AddKill(); // increment kill count in GameManager

        // Vector3 spawnPos = GetComponent<EnemyMovement>().spawnPosition;
        spawner.Respawn(enemyType); // Tell spawner to respawn at original position

        Destroy(gameObject); // remove dead enemy

    }

   
}
