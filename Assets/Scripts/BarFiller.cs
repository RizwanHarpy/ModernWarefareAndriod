using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BarFiller : MonoBehaviour
{
    public enum LoadingMode
    {
        FromPlayerPrefs,    // Character Selection -> Game
        LoadNextLevel,      // Level Complete -> Next Level
        RestartCurrent,     // Fail/Pause -> Restart
        GoToSpecificScene,  // Specific scene name
        AutoSplash          // Splash Screen startup
    }

    #region UI References
    [Header("UI References")]
    public Image loadingBar;
    public Text loadingText;
    public Image backgroundImage;
    public Sprite[] backgrounds;
    #endregion

    #region Loading Settings
    [Header("Hybrid Mode Settings")]
    public LoadingMode mode = LoadingMode.FromPlayerPrefs;

    [Header("General Settings")]
    public float minLoadDuration = 3f; // The bar will fill over this time
    public string specificSceneName = "MainMenu";
    #endregion

    private string sceneToLoad = "";

    void OnEnable()
    {
        // 1. Determine Target
        DetermineTarget();

        // 2. Set random background
        if (backgrounds != null && backgrounds.Length > 0 && backgroundImage != null)
        {
            backgroundImage.sprite = backgrounds[Random.Range(0, backgrounds.Length)];
        }

        // 3. Reset UI
        if (loadingBar != null) loadingBar.fillAmount = 0;
        if (loadingText != null) loadingText.text = "0%";

        // 4. Start Simulated Loading
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            StartCoroutine(SimulatedLoadRoutine());
        }
        else
        {
            Debug.LogError("BarFiller: No valid scene found for mode " + mode);
        }
    }

    private void Start()
    {
        Time.timeScale = 1.0f;
    }

    private void DetermineTarget()
    {
        switch (mode)
        {
            case LoadingMode.FromPlayerPrefs:
                sceneToLoad = PlayerPrefs.GetString("NextSceneToLoad", "Map 1");
                break;

            case LoadingMode.LoadNextLevel:
            case LoadingMode.RestartCurrent:
                sceneToLoad = SceneManager.GetActiveScene().name;
                break;

            case LoadingMode.GoToSpecificScene:
            case LoadingMode.AutoSplash:
                sceneToLoad = specificSceneName;
                break;
        }
    }

    IEnumerator SimulatedLoadRoutine()
    {
        float timer = 0f;

        // Fill the bar over the minLoadDuration
        while (timer < minLoadDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / minLoadDuration);

            if (loadingBar != null) loadingBar.fillAmount = progress;
            if (loadingText != null) loadingText.text = (progress * 100f).ToString("F0") + "%";

            yield return null;
        }

        // Ensure it shows 100%
        if (loadingBar != null) loadingBar.fillAmount = 1f;
        if (loadingText != null) loadingText.text = "100%";

        // Small pause for visual polish
        yield return new WaitForSeconds(0.5f);

        // ACTUALLY LOAD THE SCENE (Non-Async)
        // Note: The game will "hitch" or freeze here for a moment while loading
        SceneManager.LoadScene(sceneToLoad);
    }
}