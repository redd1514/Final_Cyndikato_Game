using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SettingsPanelController : MonoBehaviour
{
    [Header("References")]
    public GameObject settingsPanel;
    public Button settingsButton;

    [Header("Animation Settings")]
    public float slideDuration = 0.4f;
    public float slideOffset = 600f; // how far the panel moves when hidden
    public float rotationSpeed = 20f; // degrees per second while panel is visible

    private RectTransform settingsRect;
    private CanvasGroup settingsGroup;
    private RectTransform buttonRect;
    private Vector2 hiddenPos;
    private Vector2 shownPos;
    private bool isVisible = false;
    private Coroutine slideRoutine;

    void Start()
    {
        // Hook up the button click
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(TogglePanel);
            buttonRect = settingsButton.GetComponent<RectTransform>();
        }
        else
        {
            Debug.LogWarning("SettingsPanelController: settingsButton not assigned.");
        }

        // Prepare the panel (RectTransform + CanvasGroup)
        if (settingsPanel != null)
        {
            settingsRect = settingsPanel.GetComponent<RectTransform>();
            settingsGroup = settingsPanel.GetComponent<CanvasGroup>();
            if (settingsGroup == null)
                settingsGroup = settingsPanel.AddComponent<CanvasGroup>();

            shownPos = settingsRect.anchoredPosition;
            hiddenPos = shownPos + new Vector2(0f, slideOffset);

            // Start hidden
            settingsRect.anchoredPosition = hiddenPos;
            settingsGroup.alpha = 0f;
            settingsGroup.blocksRaycasts = false;
            settingsPanel.SetActive(true);
            isVisible = false;
        }
        else
        {
            Debug.LogWarning("SettingsPanelController: settingsPanel not assigned.");
        }
    }

    void Update()
    {
        // Rotate the button only while the panel is visible
        if (isVisible && buttonRect != null)
        {
            buttonRect.Rotate(0f, 0f, -rotationSpeed * Time.unscaledDeltaTime);
        }
    }

    public void TogglePanel()
    {
        if (slideRoutine != null)
            StopCoroutine(slideRoutine);

        // Toggle visibility
        if (isVisible)
            slideRoutine = StartCoroutine(SlidePanel(shownPos, hiddenPos, false));
        else
            slideRoutine = StartCoroutine(SlidePanel(hiddenPos, shownPos, true));

        isVisible = !isVisible;
    }

    IEnumerator SlidePanel(Vector2 from, Vector2 to, bool showing)
    {
        float elapsed = 0f;
        // ensure panel will receive input during animation
        settingsGroup.blocksRaycasts = true;

        while (elapsed < slideDuration)
        {
            elapsed += Time.unscaledDeltaTime; // unscaled so animation runs even if timeScale = 0
            float t = Mathf.SmoothStep(0f, 1f, elapsed / slideDuration);

            settingsRect.anchoredPosition = Vector2.Lerp(from, to, t);
            settingsGroup.alpha = Mathf.Lerp(showing ? 0f : 1f, showing ? 1f : 0f, t);

            yield return null;
        }

        settingsRect.anchoredPosition = to;
        settingsGroup.alpha = showing ? 1f : 0f;
        settingsGroup.blocksRaycasts = showing;

        // If panel just closed, optionally reset rotation to upright (uncomment if desired)
        // if (!showing && buttonRect != null) buttonRect.rotation = Quaternion.identity;
    }
}
