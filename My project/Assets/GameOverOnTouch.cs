using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverOnTouch : MonoBehaviour
{
    public string playerTag = "Player";

    private bool gameOverTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (gameOverTriggered) return;

        if (other.CompareTag(playerTag))
        {
            gameOverTriggered = true;
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");

        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // OR load a specific scene:
        // SceneManager.LoadScene("GameOverScene");
    }
}