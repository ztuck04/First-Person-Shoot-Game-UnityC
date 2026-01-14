using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int Maxhealth = 10;
    public int health = 10; // current health
    public Slider slider; // Reference to the UI slider
   
   
    private void Start()
    {
        slider = GetComponentInChildren<Slider>(); // Get the Slider component from children, so you don't have to assign it manually in inspector
        slider.maxValue = Maxhealth;
        slider.value = health; // current healthAudioManager.instance.PlayPlayerDeath();

    }


    public void TakeDamage()
    {
        health -= 2;
        slider.value = health; // Update the slider value
        Debug.Log("Player took damage. Health: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player died");
        AudioManager.instance.PlayPlayerDeath();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload the current scene
    }
}
