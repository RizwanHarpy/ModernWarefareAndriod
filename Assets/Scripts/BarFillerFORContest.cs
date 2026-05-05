using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BarFillerFORContest : MonoBehaviour
{
    public Image loadingBar;
    public Text loadingText;

    [Header("Panels")]
    public GameObject gameplayPanel; // Assign in Inspector

    private float loadingProgress = 0f;
    private float loadDuration = 4f;

    private bool isDone = false;

    void Update()
    {
        if (isDone) return;

        loadingProgress += Time.deltaTime / loadDuration;
        loadingProgress = Mathf.Clamp01(loadingProgress);

        loadingBar.fillAmount = loadingProgress;
        loadingText.text = (loadingProgress * 100f).ToString("F0") + "%";

        // ✅ When loading completes
        if (loadingProgress >= 1f)
        {
            isDone = true;

            // 👇 If ad is showing → wait
            if (AdsControl._ins != null && AdsControl._ins.IsShowingAppOpenAd())
            {
                AdsControl._ins.OnAppOpenClosed += ActivateAfterAd;
            }
            else
            {
                StartCoroutine(ActivateGameplay());
            }
        }
    }

    void ActivateAfterAd()
    {
        if (AdsControl._ins != null)
            AdsControl._ins .OnAppOpenClosed -= ActivateAfterAd;

        StartCoroutine(ActivateGameplay());
    }

    IEnumerator ActivateGameplay()
    {
        yield return new WaitForSeconds(0.2f);

        gameplayPanel.SetActive(true);
        gameObject.SetActive(false);
    }
}