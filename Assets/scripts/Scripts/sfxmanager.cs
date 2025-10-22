using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;
    [Range(0f, 1f)] public float volume = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Load saved SFX volume (default 100%)
            float saved = PlayerPrefs.GetFloat("SFXVolume", 100f);
            SetVolume(saved / 100f);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetVolume(float newVolume)
    {
        volume = Mathf.Clamp01(newVolume);
        PlayerPrefs.SetFloat("SFXVolume", volume * 100f);
    }

    public void PlaySFX(AudioSource source)
    {
        if (source != null)
        {
            source.volume = volume;
            source.Play();
        }
    }
}
