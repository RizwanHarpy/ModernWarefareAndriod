using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems; // <--- REQUIRED for dynamic listeners
using System.Collections.Generic;
using Invector;
using Invector.vCharacterController;

public class PlantBombObjective : ObjectiveBase
{
    [Header("Planting Settings")]
    public float plantHoldTime = 5f;
    public GameObject plantButtonUI;

    [Header("Bomb Visuals")]
    public GameObject bombVisualOnWall;
    public GameObject explosionVFX;

    [Header("Detonation Settings")]
    public float detonationTimer = 10f;
    public AudioSource audioSource;
    public AudioClip tickingSound;
    public AudioClip explosionSound;
    public GameObject HUDBombPlantObject;
    public GameObject StandingIndicatorPlantBOmb;


    [Header("Building Logic")]
    public GameObject buildingOriginal;
    public GameObject buildingDestroyed;

    private float currentPlantTimer = 0f;
    private bool isPlayerInZone = false;
    private bool isPlanting = false;
    private bool bombPlanted = false;
    private bool exploded = false;

    void Start()
    {
        if (plantButtonUI) plantButtonUI.SetActive(false);
        if (bombVisualOnWall) bombVisualOnWall.SetActive(false);
        if (buildingDestroyed) buildingDestroyed.SetActive(false);
        if (HUDBombPlantObject) HUDBombPlantObject.SetActive(true);
        if (StandingIndicatorPlantBOmb) StandingIndicatorPlantBOmb.SetActive(true);
    }

    void Update()
    {
        if (isCompleted || exploded) return;

        // --- PHASE 1: PLANTING ---
        if (isPlayerInZone && isPlanting && !bombPlanted)
        {
            currentPlantTimer += Time.deltaTime;
            UpdateGlobalHUD(currentPlantTimer / plantHoldTime, "PLANTING EXPLOSIVES...");

            if (currentPlantTimer >= plantHoldTime)
            {
                StartCoroutine(OnBombPlanted());
            }
        }
        else if (isPlayerInZone && !bombPlanted && currentPlantTimer > 0)
        {
            currentPlantTimer = Mathf.MoveTowards(currentPlantTimer, 0, Time.deltaTime * 2);
            UpdateGlobalHUD(currentPlantTimer / plantHoldTime, "HOLD TO PLANT");
        }

        // --- PHASE 2: ARMED & COUNTDOWN ---
        if (bombPlanted && !exploded)
        {
            detonationTimer -= Time.deltaTime;

            if (detonationTimer > 0)
            {
                UpdateGlobalHUD(detonationTimer / 10f, "DETONATION IN: " + detonationTimer.ToString("F1") + "s");
            }
            else
            {
                StartCoroutine(ExecuteExplosion());
            }
        }
    }


    #region Dynamic Listener Management
    private void SetupButtonListeners()
    {
        if (plantButtonUI == null) return;

        EventTrigger trigger = plantButtonUI.GetComponent<EventTrigger>();
        if (trigger == null) trigger = plantButtonUI.AddComponent<EventTrigger>();

        // Clear any old listeners from other plant-objectives
        trigger.triggers.Clear();

        // 1. Setup Pointer Down (Start Planting)
        EventTrigger.Entry downEntry = new EventTrigger.Entry();
        downEntry.eventID = EventTriggerType.PointerDown;
        downEntry.callback.AddListener((data) => { StartPlanting(); });
        trigger.triggers.Add(downEntry);

        // 2. Setup Pointer Up (Stop Planting)
        EventTrigger.Entry upEntry = new EventTrigger.Entry();
        upEntry.eventID = EventTriggerType.PointerUp;
        upEntry.callback.AddListener((data) => { StopPlanting(); });
        trigger.triggers.Add(upEntry);
    }

    private void RemoveButtonListeners()
    {
        if (plantButtonUI == null) return;
        EventTrigger trigger = plantButtonUI.GetComponent<EventTrigger>();
        if (trigger != null) trigger.triggers.Clear();
    }
    #endregion


    private IEnumerator OnBombPlanted()
    {
        bombPlanted = true;
        isPlanting = false;
        if (plantButtonUI) plantButtonUI.SetActive(false);
        if (bombVisualOnWall) bombVisualOnWall.SetActive(true);
        if (HUDBombPlantObject) HUDBombPlantObject.SetActive(false);
        if (StandingIndicatorPlantBOmb) StandingIndicatorPlantBOmb.SetActive(false);
        if (LevelManager.Instance)
            LevelManager.Instance.ShowNotification("BOMB PLANTED! CLEAR THE AREA!", Color.red);

        if (audioSource && tickingSound)
        {
            audioSource.clip = tickingSound;
            audioSource.loop = true;
            audioSource.Play();
        }
        yield return null;
    }

    private IEnumerator ExecuteExplosion()
    {
        exploded = true;

        // 1. UI Cleanup
        if (LevelManager.Instance) LevelManager.Instance.globalProgressContainer.SetActive(false);
        if (bombVisualOnWall) bombVisualOnWall.SetActive(false);

        // 2. Effects
        if (explosionVFX) explosionVFX.SetActive(true);
        if (audioSource)
        {
            audioSource.Stop();
            if (explosionSound) audioSource.PlayOneShot(explosionSound);
        }

        // 3. Building Destruction
        if (buildingOriginal) buildingOriginal.SetActive(false);
        if (buildingDestroyed) buildingDestroyed.SetActive(true);

        // 4. --- NEW: KILL ALL ENEMIES ---
        KillAllEnemiesInLevel();

        // 5. Completion
        isCompleted = true;

        if (TutorialManager.Instance != null)
            TutorialManager.Instance.SetStep(TutorialManager.TutorialStep.Finished);

        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.SetStep(TutorialManager.TutorialStep.HuntEnemies);
        }
        yield return new WaitForSeconds(1.5f);

        // 6. Tell Managers to finish the level
        // (Since all enemies are now dead, CheckMissionStatus will trigger Victory)
        if (LevelManager.Instance) LevelManager.Instance.CheckMissionStatus();
        if (OpenModeGameManager.Instance) OpenModeGameManager.Instance.CheckMissionStatus();
    }

    private void KillAllEnemiesInLevel()
    {
        Debug.Log("<color=red>[Building Explosion]</color> Killing all enemies in level.");

        // Find every Invector Health component in the scene
        vHealthController[] allEnemies = FindObjectsOfType<vHealthController>();

        foreach (vHealthController enemyHealth in allEnemies)
        {
            // Skip the building itself if it had health
            if (enemyHealth.gameObject == gameObject) continue;

            if (enemyHealth != null && enemyHealth.currentHealth > 0)
            {
                vDamage fatalDamage = new vDamage();
                fatalDamage.damageValue = 99999;
                fatalDamage.hitPosition = enemyHealth.transform.position;
                enemyHealth.TakeDamage(fatalDamage);
            }
        }
    }

    //void UpdateGlobalHUD(float fill, string label)
    //{
    //    if (LevelManager.Instance && LevelManager.Instance.globalProgressContainer)
    //    {
    //        LevelManager.Instance.globalProgressContainer.SetActive(true);
    //        LevelManager.Instance.globalProgressBar.fillAmount = fill;
    //        LevelManager.Instance.globalProgressText.text = label;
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
    // --- TRIGGER DETECTION ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = true;
            if (!bombPlanted)
            {
                plantButtonUI.SetActive(true);
                SetupButtonListeners(); // Hook this specific bomb to the button
            }
 
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInZone = false;
            isPlanting = false;
            RemoveButtonListeners(); // Stop button control
            if (plantButtonUI) plantButtonUI.SetActive(false);

            // FORCED FIX: Hide bar on exit
            if (TutorialManager.Instance != null && TutorialManager.Instance.globalProgressContainer != null)
                TutorialManager.Instance.globalProgressContainer.SetActive(false);

            if (!bombPlanted && LevelManager.Instance && LevelManager.Instance.globalProgressContainer)
                LevelManager.Instance.globalProgressContainer.SetActive(false);
        }
    }

    public void StartPlanting() { if (isPlayerInZone) isPlanting = true; }
    public void StopPlanting() { isPlanting = false; }
}