using UnityEngine;
using UnityEngine.UI;

public class SFXSlider : MonoBehaviour
{
    public Slider slider;
    private const string PREF_KEY = "SFXVolume";

    private void Start()
    {
        if (slider == null)
        {
            Debug.LogError("SFXSlider: No slider assigned!");
            return;
        }

        slider.minValue = 0f;
        slider.maxValue = 100f;

        float saved = PlayerPrefs.HasKey(PREF_KEY) ? PlayerPrefs.GetFloat(PREF_KEY) : 100f;
        slider.value = saved;
        ApplyVolume(saved);

        slider.onValueChanged.AddListener(ApplyVolume);
    }

    private void ApplyVolume(float sliderValue)
    {
        float normalized = Mathf.Clamp01(sliderValue / 100f);
        float adjusted = Mathf.Pow(normalized, 2f);

        if (SFXManager.Instance != null)
            SFXManager.Instance.SetVolume(adjusted);

        PlayerPrefs.SetFloat(PREF_KEY, sliderValue);
    }
}
