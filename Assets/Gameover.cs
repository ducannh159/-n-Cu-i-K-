using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    // ===== hiện Game Over =====
    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // ===== chơi lại =====
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ===== về menu (DÙNG INDEX → KHÔNG LỖI) =====
    public void Menu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // 0 = Menu
    }
}