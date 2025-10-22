using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public Slider slider;
    private const string PREF_KEY = "MusicVolume";

    private void Start()
    {
        // Make sure your slider is assigned
        if (slider == null)
        {
            Debug.LogError("VolumeSlider: No slider assigned!");
            return;
        }

        // 🔹 Set min & max values for safety
        slider.minValue = 0f;
        slider.maxValue = 100f;

        // 🔹 Here's the important line you asked about:
        // If there’s a saved value, use it. Otherwise, start at 100.
        float saved = PlayerPrefs.HasKey(PREF_KEY) ? PlayerPrefs.GetFloat(PREF_KEY) : 100f;
        slider.value = saved;

        // 🔹 Apply the volume right away
        ApplyVolume(saved);

        // 🔹 Listen for changes
        slider.onValueChanged.AddListener(ApplyVolume);
    }

    private void ApplyVolume(float sliderValue)
    {
        // Convert 0–100 to 0–1 range
        float normalized = Mathf.Clamp01(sliderValue / 100f);

        // Optional: make volume feel more natural
        float adjusted = Mathf.Pow(normalized, 2f);

        // Send it to your MusicManager
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetVolume(adjusted);

        // Save slider’s position (0–100)
        PlayerPrefs.SetFloat(PREF_KEY, sliderValue);
    }
}
