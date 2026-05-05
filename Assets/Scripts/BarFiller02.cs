using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BarFiller02 : MonoBehaviour
{
    [Header("UI References")]
    public Image loadingBar;
    public Text loadingText;

    [Header("Scene Settings")]
    public string tutorialSceneName = "TutorialScene";
    public string mainMenuSceneName = "MainMenu";
    public float minLoadDuration = 3f;

    private string sceneToLoad = "";

    void Start()
    {
        Time.timeScale = 1.0f;

        // 1. Check if Tutorial is completed
        if (PlayerPrefs.GetInt("TutorialCompleted", 0) == 0)
        {
            sceneToLoad = tutorialSceneName;
            Debug.Log("First time player: Loading Tutorial...");
        }
        else
        {
            sceneToLoad = mainMenuSceneName;
            Debug.Log("Returning player: Loading Main Menu...");
        }

        // 2. Start Simulation & Loading
        if (loadingBar != null) loadingBar.fillAmount = 0;
        StartCoroutine(SimulatedLoadRoutine());
    }

    IEnumerator SimulatedLoadRoutine()
    {
        float timer = 0f;

        // Fill the bar over the minLoadDuration to simulate loading progress
        while (timer < minLoadDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / minLoadDuration);

            if (loadingBar != null) loadingBar.fillAmount = progress;
            if (loadingText != null)
            {
                loadingText.text = " " + (progress * 100f).ToString("F0") + "%";
            }

            yield return null; // Keep the UI updating frame by frame
        }

        // Ensure UI shows 100% clearly
        if (loadingBar != null) loadingBar.fillAmount = 1f;
        if (loadingText != null) loadingText.text = " ";

        // Small delay for visual polish so player sees the 100%
        yield return new WaitForSeconds(0.5f);

        // ACTUALLY LOAD THE SCENE (Non-Async / Blocking)
        // Note: The screen will freeze for a brief moment here as Unity loads the scene
        SceneManager.LoadScene(sceneToLoad);
    }
}