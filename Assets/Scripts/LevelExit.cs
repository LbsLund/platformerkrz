using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public bool isFinalLevel = false;
    public GameObject winScreenUI;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isFinalLevel)
            {
                if (winScreenUI != null)
                {
                    winScreenUI.SetActive(true);
                    Time.timeScale = 0f; // Freezes the game
                }
                else
                {
                    Debug.LogError("Win Screen UI is not assigned in the Inspector on this LevelExit!");
                }
            }
            else
            {
                // Safely find the LevelManager even if it was just loaded in the new scene
                LevelManager manager = FindAnyObjectByType<LevelManager>();
                if (manager != null)
                {
                    manager.LoadNextLevel();
                }
                else
                {
                    Debug.LogError("LevelManager could not be found in the current scene!");
                }
            }
        }
    }
}