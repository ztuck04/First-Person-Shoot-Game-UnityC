using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

   // public AudioSource background; // for background music
    public AudioSource sfxSource;   // for sound effects
    public AudioClip killCountClip;

    public AudioClip shootClip;
    public AudioClip playerDeathClip;
    public AudioClip enemyDeathClip;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    public void PlayKillCountSound()
    {
        sfxSource.PlayOneShot(killCountClip);
    }


    public void PlayShoot()
    {
        sfxSource.PlayOneShot(shootClip);
    }

    public void PlayPlayerDeath()
    {
        sfxSource.PlayOneShot(playerDeathClip);
    }

    public void PlayEnemyDeath()
    {
        sfxSource.PlayOneShot(enemyDeathClip);
    }
}
