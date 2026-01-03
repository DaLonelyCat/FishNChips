using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject pausePanel; // Seret objek PausePanel dari Hierarchy ke sini

    private bool isPaused = false;

    void Start()
    {
        // Memastikan panel tertutup dan game berjalan saat scene baru dimuat
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
            isPaused = false;
        }
    }

    void Update()
    {
        // Menggunakan tombol Q untuk membuka/menutup menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                PauseGame();
            }
        }
    }

    // Fungsi untuk mengaktifkan Pause
    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // Menghentikan waktu game
        isPaused = true;
    }

    // Fungsi untuk melanjutkan game (Bisa dipanggil tombol Resume)
    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f; // Menjalankan waktu kembali
        isPaused = false;
    }

    // Fungsi untuk mengulang level dari awal
    public void Restart()
    {
        Time.timeScale = 1f; // Penting: Reset waktu sebelum pindah scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Fungsi untuk kembali ke Main Menu
    public void ExitToMenu()
    {
        Time.timeScale = 1f; // Penting: Reset waktu agar menu tidak ikut macet
        SceneManager.LoadScene("MainMenu"); // Pastikan nama scene di Build Settings adalah "MainMenu"
    }
}