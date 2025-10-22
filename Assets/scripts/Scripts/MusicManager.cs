using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance; // Global reference
    public AudioSource musicSource;      // The background music source

    private void Awake()
    {
        // Keep only one instance across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetVolume(float value)
    {
        if (musicSource != null)
            musicSource.volume = value;
    }
}
