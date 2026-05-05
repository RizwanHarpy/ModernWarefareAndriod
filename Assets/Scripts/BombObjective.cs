using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using Invector;
using Invector.vCharacterController;
using Opsive.Shared.Events;

public class BombObjective : ObjectiveBase
{
    [Header("Invector Settings")]
    public vHealthController bombHealth;

    [Header("Audio Settings")]
    public AudioSource tickAudioSource;
    public AudioClip slowTickClip;
    public AudioClip fastTickClip;

    [Header("Status UI Panels")]
    public GameObject defuseSuccessPanel;
    public GameObject bombExplodedPanel;

    [Header("Visual Feedback GameObjects")]
    public GameObject defusedVisual;
    public GameObject explodedVisual;

    [Header("Timer Settings")]
    public float timeRemaining = 60f;
    public Text mainTimerText;
    public Text nanoTimerText;
    public GameObject explosionVFX;

    [Header("HUD Reference")]
    public GameObject bombHUDIndicator;
    public GameObject StandingIndicator;

    [Header("Cinematic & Shake Settings")]
    public GameObject explosionCamera;
    public float preExplosionDelay = 0.5f;
    public float postExplosionDelay = 3.0f;
    public float shakeDuration = 0.8f;
    public float shakeMagnitude = 0.4f;

    [Header("Defuse Settings")]
    public float defuseHoldTime = 5f;
    public GameObject defuseButtonUI;

    private float currentDefuseTimer = 0f;
    private bool isPlayerInZone = false;
    private bool isDefusing = false;
    private bool sequenceStarted = false;

    void Start()
    {
        if (defuseButtonUI) defuseButtonUI.SetActive(false);
        if (nanoTimerText) nanoTimerText.gameObject.SetActive(false);
        if (explosionCamera) explosionCamera.SetActive(false);
        if (explosionVFX) explosionVFX.SetActive(false);
        if (bombHUDIndicator) bombHUDIndicator.SetActive(true);
        if (defuseSuccessPanel) defuseSuccessPanel.SetActive(false);
        if (bombExplodedPanel) bombExplodedPanel.SetActive(false);
        if (defusedVisual) defusedVisual.SetActive(false);
        if (explodedVisual) explodedVisual.SetActive(false);

        if (tickAudioSource && slowTickClip)
        {
            tickAudioSource.clip = slowTickClip;
            tickAudioSource.loop = true;
            tickAudioSource.Play();
        }

        if (bombHealth != null)
        {
            bombHealth.onDead.AddListener((obj) => {
                if (!sequenceStarted) StartCoroutine(ExplosionSequence());
            });
        }
    }

    void Update()
    {
        if (sequenceStarted || isCompleted)
        {
            if (tickAudioSource && tickAudioSource.isPlaying) tickAudioSource.Stop();
            return;
        }

        // Navmesh Target Update
        if (navigationPoint != null)
        {
            //if (LevelManager.Instance != null) LevelManager.Instance.UpdateNavigation(navigationPoint);
            if (OpenModeGameManager.Instance != null) OpenModeGameManager.Instance.UpdateNavigation(navigationPoint);
            if (TutorialManager.Instance != null) TutorialManager.Instance.UpdateNavigation(navigationPoint);
        }

        // Timer Logic
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
            if (timeRemaining <= 10f && tickAudioSource.clip != fastTickClip)
            {
                tickAudioSource.clip = fastTickClip;
                tickAudioSource.Play();
            }
        }
        else
        {
            StartCoroutine(ExplosionSequence());
        }

        // Defuse Interaction
        if (isPlayerInZone)
        {
            if (isDefusing)
            {
                currentDefuseTimer += Time.deltaTime;
                UpdateGlobalHUD(currentDefuseTimer / defuseHoldTime, "DEFUSING BOMB...");
                if (currentDefuseTimer >= defuseHoldTime) DefuseSuccess();
            }
            else if (currentDefuseTimer > 0)
            {
                currentDefuseTimer = Mathf.MoveTowards(currentDefuseTimer, 0, Time.deltaTime * 2);
                UpdateGlobalHUD(currentDefuseTimer / defuseHoldTime, "HOLD TO DEFUSE");
            }
            else
            {
                HideGlobalHUD();
            }
        }
    }

    #region HUD Management
    void UpdateGlobalHUD(float fill, string label)
    {
        if (LevelManager.Instance != null && LevelManager.Instance.globalProgressContainer != null)
        {
            LevelManager.Instance.globalProgressContainer.SetActive(true);
            LevelManager.Instance.globalProgressBar.fillAmount = fill;
            
        }
        else if (OpenModeGameManager.Instance != null && OpenModeGameManager.Instance.globalProgressContainer != null)
        {
            OpenModeGameManager.Instance.globalProgressContainer.SetActive(true);
            OpenModeGameManager.Instance.globalProgressBar.fillAmount = fill;
            
        }
        else if (TutorialManager.Instance != null && TutorialManager.Instance.globalProgressContainer != null)
        {
            TutorialManager.Instance.globalProgressContainer.SetActive(true);
            TutorialManager.Instance.globalProgressBar.fillAmount = fill;
            
        }
    }

    void HideGlobalHUD()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.globalProgressContainer != null)
            LevelManager.Instance.globalProgressContainer.SetActive(false);

        if (OpenModeGameManager.Instance != null && OpenModeGameManager.Instance.globalProgressContainer != null)
            OpenModeGameManager.Instance.globalProgressContainer.SetActive(false);

        if (TutorialManager.Instance != null && TutorialManager.Instance.globalProgressContainer != null)
            TutorialManager.Instance.globalProgressContainer.SetActive(false);
    }
    #endregion

    void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);
        mainTimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (timeRemaining <= 10f && nanoTimerText != null)
        {
            nanoTimerText.gameObject.SetActive(true);
            int s = Mathf.FloorToInt(timeRemaining);
            int ms = Mathf.FloorToInt((timeRemaining % 1) * 100);
            nanoTimerText.text = string.Format("{0:00}:{1:00}", s, ms);
            nanoTimerText.color = Color.red;
            mainTimerText.color = Color.red;
        }
    }

    IEnumerator ExplosionSequence()
    {
        sequenceStarted = true;
        if (tickAudioSource) tickAudioSource.Stop();
        RemoveButtonListeners();

        if (bombHUDIndicator) bombHUDIndicator.SetActive(false);
        if (defuseButtonUI) defuseButtonUI.SetActive(false);
        if (explodedVisual) explodedVisual.SetActive(true);
        HideGlobalHUD();

        Camera playerCam = Camera.main;
        if (playerCam != null) playerCam.gameObject.SetActive(false);
        if (explosionCamera) explosionCamera.SetActive(true);

        yield return new WaitForSeconds(preExplosionDelay);

        if (explosionVFX) explosionVFX.SetActive(true);
        if (bombExplodedPanel) bombExplodedPanel.SetActive(true);
        StartCoroutine(ShakeCamera(explosionCamera.transform));
        KillEveryoneInLevel();

        yield return new WaitForSeconds(postExplosionDelay);

        if (LevelManager.Instance != null) LevelManager.Instance.TriggerFail();
        if (OpenModeGameManager.Instance != null) OpenModeGameManager.Instance.TriggerFail();
        //if (TutorialManager.Instance != null) TutorialManager.Instance.TriggerFail();
    }

    private void KillEveryoneInLevel()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            var receivers = player.GetComponentsInChildren<vIDamageReceiver>();
            vDamage fatalDamage = new vDamage();
            fatalDamage.damageValue = 99999;
            foreach (var receiver in receivers) receiver.TakeDamage(fatalDamage);
        }

        vHealthController[] allHealthObjects = FindObjectsOfType<vHealthController>();
        foreach (vHealthController health in allHealthObjects)
        {
            if (health == bombHealth) continue;
            if (health != null && health.currentHealth > 0)
            {
                vDamage enemyFatal = new vDamage();
                enemyFatal.damageValue = 99999;
                health.TakeDamage(enemyFatal);
            }
        }
    }

    IEnumerator ShakeCamera(Transform camTransform)
    {
        Vector3 originalPos = camTransform.localPosition;
        float elapsed = 0.0f;
        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;
            camTransform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        camTransform.localPosition = originalPos;
    }

    void DefuseSuccess()
    {
        isCompleted = true;
        isDefusing = false;
        RemoveButtonListeners();

        if (defuseButtonUI) defuseButtonUI.SetActive(false);
        if (bombHUDIndicator) bombHUDIndicator.SetActive(false);
        if (StandingIndicator) StandingIndicator.SetActive(false);
        if (defusedVisual) StartCoroutine(ShowTempVisual(defusedVisual, 3f));
        if (TutorialManager.Instance != null)
            TutorialManager.Instance.SetStep(TutorialManager.TutorialStep.CaptureTask);
        HideGlobalHUD();

        if (LevelManager.Instance != null) LevelManager.Instance.CheckMissionStatus();
        if (OpenModeGameManager.Instance != null) OpenModeGameManager.Instance.CheckMissionStatus();

        if (TutorialManager.Instance != null)
            TutorialManager.Instance.SetStep(TutorialManager.TutorialStep.CaptureTask);
    }

    private IEnumerator ShowTempVisual(GameObject obj, float delay)
    {
        obj.SetActive(true);
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }

    #region Listener Management
    private void SetupButtonListeners()
    {
        if (defuseButtonUI == null) return;
        EventTrigger trigger = defuseButtonUI.GetComponent<EventTrigger>();
        if (trigger == null) trigger = defuseButtonUI.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        EventTrigger.Entry downEntry = new EventTrigger.Entry();
        downEntry.eventID = EventTriggerType.PointerDown;
        downEntry.callback.AddListener((data) => { StartDefusing(); });
        trigger.triggers.Add(downEntry);

        EventTrigger.Entry upEntry = new EventTrigger.Entry();
        upEntry.eventID = EventTriggerType.PointerUp;
        upEntry.callback.AddListener((data) => { StopDefusing(); });
        trigger.triggers.Add(upEntry);
    }

    private void RemoveButtonListeners()
    {
        if (defuseButtonUI == null) return;
        EventTrigger trigger = defuseButtonUI.GetComponent<EventTrigger>();
        if (trigger != null) trigger.triggers.Clear();
    }
    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;
            if (!sequenceStarted && !isCompleted)
            {
                if (defuseButtonUI)
                {
                    defuseButtonUI.SetActive(true);
                    SetupButtonListeners();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;
            isDefusing = false;
            RemoveButtonListeners();
            if (defuseButtonUI) defuseButtonUI.SetActive(false);
            // FORCED FIX: Hide bar on exit
            if (TutorialManager.Instance != null && TutorialManager.Instance.globalProgressContainer != null)
                TutorialManager.Instance.globalProgressContainer.SetActive(false);
            HideGlobalHUD();
        }
    }

    public void StartDefusing() { if (isPlayerInZone) isDefusing = true; }
    public void StopDefusing() { isDefusing = false; }
}