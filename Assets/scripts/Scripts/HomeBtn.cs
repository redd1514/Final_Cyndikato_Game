using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeButton : MonoBehaviour
{
    public string mainMenuSceneName = "MainScene"; 

    private void Start()
    {

        Button button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(GoToMainMenu);
        else
            Debug.LogError("HomeButton: No Button component found on this GameObject!");
    }

    public void GoToMainMenu()
    {
      
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
