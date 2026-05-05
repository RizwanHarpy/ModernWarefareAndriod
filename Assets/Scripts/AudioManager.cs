using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    [Header("Music Clips")]
    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;

    [Header("SFX Clips")]
    public AudioClip buttonClickSFX;

    [Header("Transition Settings")]
    public float fadeDuration = 1.0f;
    public string menuSceneName = "MainMenu";

    private bool isFading = false;
    private bool isReadyToPlaySFX = false; // Safety check for startup sound

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Prevent sounds from playing during the first 0.5 seconds of game launch
        StartCoroutine(EnableSFXAfterDelay());
    }

    private IEnumerator EnableSFXAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        isReadyToPlaySFX = true;
    }

    private void Update()
    {
        if (!isFading) musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == menuSceneName)
            PlayMusic(mainMenuMusic);
        else
            PlayMusic(gameplayMusic);
    }

    public void PlayMusic(AudioClip newClip)
    {
        if (musicSource.clip == newClip) return;
        StartCoroutine(FadeMusicTransition(newClip));
    }

    private IEnumerator FadeMusicTransition(AudioClip newClip)
    {
        isFading = true;
        if (musicSource.isPlaying)
        {
            float startVol = musicSource.volume;
            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                musicSource.volume = Mathf.Lerp(startVol, 0, t / fadeDuration);
                yield return null;
            }
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.loop = true;
        musicSource.Play();

        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(0, musicVolume, t / fadeDuration);
            yield return null;
        }

        musicSource.volume = musicVolume;
        isFading = false;
    }

    public void PlayButtonClick()
    {
        // Only play if the clip exists AND the 0.5s startup delay has passed
        if (isReadyToPlaySFX && buttonClickSFX != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(buttonClickSFX, sfxVolume);
        }
    }
}