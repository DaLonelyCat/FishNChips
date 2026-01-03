using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Wajib ditambahkan untuk menggunakan Coroutine

public class MainMenuManager : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip clickSFX;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayClickSound()
    {
        if (audioSource != null && clickSFX != null)
        {
            audioSource.PlayOneShot(clickSFX);
        }
    }

    // Fungsi yang dipanggil tombol Start sekarang
    public void StartGame()
    {
        StartCoroutine(WaitAndStart());
    }

    IEnumerator WaitAndStart()
    {
        // 1. Putar suara dulu
        PlayClickSound();

        // 2. Tunggu selama 0.5 detik (atau sesuaikan dengan panjang suara klikmu)
        // Gunakan waitForSecondsRealtime agar tidak terpengaruh TimeScale
        yield return new WaitForSecondsRealtime(0.9f);

        // 3. Baru pindah scene
        SceneManager.LoadScene("FightArena");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}