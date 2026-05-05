using Invector;
using Invector.vCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CaptureZone : MonoBehaviour
{
    public enum ZoneOwner { Neutral, Player, Enemy }


    [Header("Navigation")]
    public Transform navigationPoint; // The "Cube" for this specific checkpoint


    [Header("Settings")]
    public float captureTimeTarget = 10f;
    public ZoneOwner currentOwner = ZoneOwner.Neutral;

    [Header("Visual Marks")]
    public GameObject neutralMark;
    public GameObject playerMark;
    public GameObject enemyMark;

    [Header("Visual Feedback GameObjects")]
    public GameObject capturedVisual; // Drag your "Checkpoint Captured" image here


    public GameObject StandingIndicatorCheckpoint;
    [Header("Internal UI (Individual)")]
    public GameObject progressUI; // Individual world-space UI (optional)
    public Image progressBar;
    public Image progressColor;

    private float playerProgress = 0f;
    private float enemyProgress = 0f;

    private List<GameObject> playersInZone = new List<GameObject>();
    private List<GameObject> enemiesInZone = new List<GameObject>();

    void Start()
    {
        UpdateVisuals();
        if (progressUI) progressUI.SetActive(false);
        if (StandingIndicatorCheckpoint) StandingIndicatorCheckpoint.SetActive(true);

    }

    void Update()
    {
        CleanDeadEntities();

        bool playerPresent = playersInZone.Count > 0;
        bool enemyPresent = enemiesInZone.Count > 0;

        if (playerPresent || enemyPresent)
        {
            // Something is happening, show HUD
            if (playerPresent && enemyPresent)
            {
                UpdateGlobalHUD(playerProgress / captureTimeTarget, "ZONE CONTESTED!");
            }
            else if (playerPresent)
            {
                CaptureStep(ref playerProgress, ref enemyProgress, ZoneOwner.Player);
                UpdateGlobalHUD(playerProgress / captureTimeTarget, "CAPTURING ZONE...");
            }
            else if (enemyPresent)
            {
                CaptureStep(ref enemyProgress, ref playerProgress, ZoneOwner.Enemy);
                UpdateGlobalHUD(enemyProgress / captureTimeTarget, "ENEMY CAPTURING!");
            }
        }
        else
        {
            // Zone is empty, make sure HUD for this zone is off
            // (Only hide if this specific zone was the one showing the HUD)
            // We handle this in OnTriggerExit for safety
        }
    }

    //private void UpdateGlobalHUD(float fill, string label)
    //{
    //    // Safety check for Level Manager
    //    if (LevelManager.Instance != null && LevelManager.Instance.globalProgressContainer != null)
    //    {
    //        if (!LevelManager.Instance.globalProgressContainer.activeSelf)
    //            LevelManager.Instance.globalProgressContainer.SetActive(true);

    //        LevelManager.Instance.globalProgressBar.fillAmount = fill;
    //        LevelManager.Instance.globalProgressText.text = label;
    //    }
    //    // Safety check for Open Mode Manager
    //    else if (OpenModeGameManager.Instance != null && OpenModeGameManager.Instance.mainGameplayHUD != null)
    //    {
    //        // Note: Ensure globalProgressContainer exists in your OpenModeGameManager
    //        if (OpenModeGameManager.Instance.globalProgressContainer != null)
    //        {
    //            if (!OpenModeGameManager.Instance.globalProgressContainer.activeSelf)
    //                OpenModeGameManager.Instance.globalProgressContainer.SetActive(true);

    //            OpenModeGameManager.Instance.globalProgressBar.fillAmount = fill;
    //            OpenModeGameManager.Instance.globalProgressText.text = label;
    //        }
    //    }
    //}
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
        // --- ADD THIS BLOCK ---
        else if (TutorialManager.Instance != null && TutorialManager.Instance.globalProgressContainer != null)
        {
            TutorialManager.Instance.globalProgressContainer.SetActive(true);
            TutorialManager.Instance.globalProgressBar.fillAmount = fill;
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) playersInZone.Remove(other.gameObject);
        if (other.CompareTag("Enemy")) enemiesInZone.Remove(other.gameObject);

        if (playersInZone.Count == 0 && enemiesInZone.Count == 0)
        { // FORCED FIX: Hide bar on exit
            if (TutorialManager.Instance != null && TutorialManager.Instance.globalProgressContainer != null)
                TutorialManager.Instance.globalProgressContainer.SetActive(false);
            HideGlobalHUD();
        }
    }
    private void HideGlobalHUD()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.globalProgressContainer != null)
            LevelManager.Instance.globalProgressContainer.SetActive(false);

        if (OpenModeGameManager.Instance != null && OpenModeGameManager.Instance.globalProgressContainer != null)
            OpenModeGameManager.Instance.globalProgressContainer.SetActive(false);
    }


    private void CaptureStep(ref float activeProgress, ref float opposingProgress, ZoneOwner team)
    {
        if (opposingProgress > 0)
        {
            opposingProgress -= Time.deltaTime * 1.5f;
            if (opposingProgress < 0) opposingProgress = 0;
            UpdateUI(opposingProgress, (team == ZoneOwner.Player ? ZoneOwner.Enemy : ZoneOwner.Player));
        }
        else
        {
            activeProgress += Time.deltaTime;
            if (activeProgress >= captureTimeTarget)
            {
                activeProgress = captureTimeTarget;
                if (currentOwner != team)
                {
                    currentOwner = team;
                    UpdateVisuals();
                    if (capturedVisual) StartCoroutine(ShowTempVisual(capturedVisual, 3f));

                    if (TutorialManager.Instance != null)
                        TutorialManager.Instance.SetStep(TutorialManager.TutorialStep.HuntEnemies);

                }
                if (StandingIndicatorCheckpoint) StandingIndicatorCheckpoint.SetActive(false);
                HideGlobalHUD();

            }// Inform Managers to check if mission is now complete
            if (LevelManager.Instance != null) LevelManager.Instance.CheckMissionStatus();
            if (OpenModeGameManager.Instance != null) OpenModeGameManager.Instance.CheckMissionStatus();
            UpdateUI(activeProgress, team);
        }
    }
    private IEnumerator ShowTempVisual(GameObject obj, float delay)
    {
        obj.SetActive(true);
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }

    void UpdateVisuals()
    {
        if (neutralMark) neutralMark.SetActive(currentOwner == ZoneOwner.Neutral);
        if (playerMark) playerMark.SetActive(currentOwner == ZoneOwner.Player);
        if (enemyMark) enemyMark.SetActive(currentOwner == ZoneOwner.Enemy);
    }

    void UpdateUI(float val, ZoneOwner team)
    {
        if (progressBar) progressBar.fillAmount = val / captureTimeTarget;
        if (progressColor) progressColor.color = (team == ZoneOwner.Player) ? Color.blue : Color.red;
    }

    void CleanDeadEntities()
    {
        enemiesInZone.RemoveAll(e => e == null || e.GetComponent<vHealthController>().currentHealth <= 0);
        playersInZone.RemoveAll(p => p == null);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playersInZone.Add(other.gameObject);
        else if (other.CompareTag("Enemy")) enemiesInZone.Add(other.gameObject);
    }
}