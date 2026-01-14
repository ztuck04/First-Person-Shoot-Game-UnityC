using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // singleton reference

    
    private int killCount = 0;


    [Header("UI ")]
    public TextMeshProUGUI killCountText;

    private void Awake() // runs when the script is loaded
    {
        

        killCountText.text = "" + killCount;
        // ensure only one instance exists
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void Quit()
    {
        Debug.Log("Quit button pressed!");
        Application.Quit(); // Works in built game
    }

    public void AddKill()
    {
        killCount++;
        
        if (killCount % 5 == 0)
        {
            AudioManager.instance.PlayKillCountSound();
        }

        killCountText.text = "" + killCount;
        killCountText.color = Color.red;
    }
}

