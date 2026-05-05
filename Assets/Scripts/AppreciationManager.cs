using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AppreciationManager : MonoBehaviour
{
    public static AppreciationManager Instance;

    [Header("UI & Audio")]
    public Text appreciationDisplay;
    public AudioSource appreciationSource;

    [Header("Random Appreciation Settings")]
    public AudioClip[] appreciationSFX = new AudioClip[10];
    private string[] appreciationTexts = new string[10] {
        "EXCELLENT!", "GREAT JOB!", "UNSTOPPABLE!", "AWESOME!", "FANTASTIC!",
        "KILLER!", "AMAZING!", "IMPRESSIVE!", "WELL DONE!", "BRAVO!"
    };

    [Header("Headshot Settings")]
    public AudioClip headshotSFX; // Assign your Headshot sound here
    public string headshotText = "HEADSHOT!";
    public Color headshotColor = Color.red; // Optional: make headshot text red
    public Color normalColor = Color.yellow; // Optional: default color

    private Coroutine appreciationCoroutine;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        if (appreciationDisplay) appreciationDisplay.gameObject.SetActive(false);
    }

    // Standard trigger for normal kills
    public void TriggerAppreciation()
    {
        int randomIndex = Random.Range(0, appreciationTexts.Length);
        AudioClip clip = (appreciationSFX.Length > randomIndex) ? appreciationSFX[randomIndex] : null;

        ShowAppreciation(appreciationTexts[randomIndex], clip, normalColor);
    }

    // Specific trigger for Headshots
    public void TriggerHeadshotAppreciation()
    {
        ShowAppreciation(headshotText, headshotSFX, headshotColor);
    }

    private void ShowAppreciation(string text, AudioClip clip, Color textColor)
    {
        if (appreciationDisplay == null) return;

        appreciationDisplay.text = text;
        appreciationDisplay.color = textColor;

        if (appreciationSource != null && clip != null)
        {
            appreciationSource.PlayOneShot(clip);
        }

        if (appreciationCoroutine != null) StopCoroutine(appreciationCoroutine);
        appreciationCoroutine = StartCoroutine(ShowTextRoutine());
    }

    IEnumerator ShowTextRoutine()
    {
        appreciationDisplay.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.2f); // Slightly longer for headshots
        appreciationDisplay.gameObject.SetActive(false);
    }
}