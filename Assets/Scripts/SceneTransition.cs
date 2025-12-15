using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public string sceneToLoad = "LeftArea";
    public Vector2 playerSpawnPosition; // Where player should spawn in next scene

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Save spawn position before loading scene
            PlayerPrefs.SetFloat("SpawnX", playerSpawnPosition.x);
            PlayerPrefs.SetFloat("SpawnY", playerSpawnPosition.y);

            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
