using UnityEngine;
using UnityEngine.UI;
using ControlFreak2;
using Invector.vCharacterController;
using System.Collections;
using System.Collections.Generic;
using Invector;
using UnityEngine.SceneManagement;
// --- ADD THIS FOR AUTO UNSCOPE ---
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    [Header("VFX Settings")]
    public GameObject deathVFXPrefab; // <--- ASSIGN YOUR VFX PREFAB HERE
    public GameObject tutorialBuildingExplosionVFX; // <--- NEW: Reference for building explosion VFX

    [Header("Player Reference")]
    public GameObject playerObject;

    [Header("Inventory UI Logic (Tutorial Bypass)")]
    public List<WeaponSelector> weaponButtons = new List<WeaponSelector>();
    public GameObject[] lockIcons;

    public enum TutorialStep
    {
        Move, Look, PickGun, GoToCombatZone, Scope, AimAtEnemy, ShootEnemy, Unscope,
        PickAmmo, AutoShoot, OpenInventory, SelectWeapon, CloseInventory,
        DefuseTask, CaptureTask, HuntEnemies, PlantTask, Finished

    }
    public TutorialStep currentStep;

    [Header("UI Instruction Panels")]
    public GameObject moveUI;
    public GameObject lookUI;
    public GameObject pickGunUI;
    public GameObject combatZoneUI;
    public GameObject scopeUI;
    public GameObject aimUI;
    public GameObject shootUI;
    public GameObject unscopeUI;
    public GameObject pickAmmoUI;
    public GameObject autoShootUI;
    public GameObject openInventoryUI;
    public GameObject selectWeaponUI;
    public GameObject closeInventoryUI;
    public GameObject defuseUI;   // NEW
    public GameObject captureUI;  // NEW
    public GameObject plantUI;    // NEW
    public GameObject huntUI;
    public GameObject completionPanel;

    [Header("Global Mission HUD")] // <--- NEW: Added for Progress Bars
    public GameObject globalProgressContainer;
    public Image globalProgressBar;
    public Text globalProgressText;



    [Header("HUD Enemy Tracking")] // <--- NEW
    public Text remainingEnemiesHUDText;
    private int totalTutorialEnemies;

    [Header("Victory Stats UI References")] // <--- NEW
    public Text reviveStatText;
    public Text headshotStatText;
    public Text totalKillStatText;
    public Text objectiveStatText;
    public Text totalRewardStatText;

    [Header("Coin Rewards Settings")] // <--- NEW
    public int coinsPerHeadshot = 20;
    public int coinsPerKill = 50;
    public int coinsPerObjective = 500; // Large bonus for finishing tutorial
    public int coinsPerRevive = 0;


    [Header("Weapon Selector UI (Your Custom Panels)")]
    public GameObject Weapon_Selector_Panel;
    public GameObject MainGameplayPanel;
    [Header("Tutorial Completion Panels")]
    public GameObject tutorialLoadingPanel; // Assign a loading panel to show during scene transition


    [Header("Objective Holders")]
    public GameObject defuseHolder;
    public GameObject captureHolder;
    public GameObject plantHolder;


    [Header("Tutorial Specific Objectives")] // <--- NEW: Drag your Tutorial Bomb/Zone/Plant here
    public BombObjective tutorialBomb;
    public CaptureZone tutorialZone;
    public PlantBombObjective tutorialPlant;


    [Header("CF2 Component References")]
    public TouchJoystick joystick;
    public TouchTrackPad trackpad;
    public TouchButton scopeBtn, shootBtn, reloadBtn;
    public GameObject inventoryOpenBtnOnHUD;





    [Header("World Objects")]
    public NavmeshPathDraw pathDrawer;
    public GameObject gunTrigger, combatZoneTrigger, ammoPickup;
    public GameObject enemy1, enemy2;


    [Header("Headshot System")] // <--- NEW
    public GameObject headshotUIObject;
    public float headshotDisplayTime = 1.5f;
    private Coroutine headshotCoroutine;


    [Header("Final Hunt Phase")]
    public GameObject[] huntEnemies;
    private int currentHuntIndex = 0;

    [Header("Settings")]
    public float completionDelay = 2.0f;

    private Camera mainCam;

    // Tracker variables for Victory Screen
    private int sessionHeadshots = 0;

    private int sessionKills = 0;

    void Awake() => Instance = this;

    void Start()
    {
        mainCam = Camera.main;
        Time.timeScale = 1;

        // 1. LOCK the Opsive crosshairs globally at the start
        Opsive.UltimateCharacterController.UI.CrosshairsMonitor.s_TutorialUnlocked = false;
        // Calculate total enemies: Enemy1 + Enemy2 + the Hunt Array
        totalTutorialEnemies = 2 + (huntEnemies != null ? huntEnemies.Length : 0);
        UpdateEnemyHUD(); // Initialize the text

        ResetWorldObjects();
        SetStep(TutorialStep.Move);
    }

    void ResetWorldObjects()
    {
        GameObject[] panels = { moveUI, lookUI, pickGunUI, combatZoneUI, scopeUI, aimUI, shootUI, unscopeUI, pickAmmoUI, autoShootUI, openInventoryUI, selectWeaponUI, closeInventoryUI, defuseUI, captureUI, plantUI, huntUI, completionPanel };
        foreach (GameObject p in panels) if (p) p.SetActive(false);

        if (Weapon_Selector_Panel) Weapon_Selector_Panel.SetActive(false);
        if (MainGameplayPanel) MainGameplayPanel.SetActive(true);

        joystick.gameObject.SetActive(false); trackpad.gameObject.SetActive(false);
        scopeBtn.gameObject.SetActive(false); shootBtn.gameObject.SetActive(false);
        reloadBtn.gameObject.SetActive(false);
        if (inventoryOpenBtnOnHUD) inventoryOpenBtnOnHUD.SetActive(false);

        gunTrigger.SetActive(true);
        combatZoneTrigger.SetActive(false);
        enemy1.SetActive(false);
        enemy2.SetActive(false);
        ammoPickup.SetActive(false);

        if (tutorialBomb) tutorialBomb.gameObject.SetActive(false);
        if (tutorialZone) tutorialZone.gameObject.SetActive(false);
        if (tutorialPlant) tutorialPlant.gameObject.SetActive(false);

        foreach (GameObject e in huntEnemies) if (e) e.SetActive(false);
    }

    void Update()
    {
        switch (currentStep)
        {
            case TutorialStep.Move:
                if (joystick.GetVector().magnitude > 0.1f) SetStep(TutorialStep.Look);
                break;
            case TutorialStep.Look:
                if (trackpad.GetSwipeDelta().magnitude > 0.01f) SetStep(TutorialStep.PickGun);
                break;
            case TutorialStep.Scope:
                if (scopeBtn.Pressed()) SetStep(TutorialStep.AimAtEnemy);
                break;
            case TutorialStep.AimAtEnemy:
                CheckAimingAtTarget(enemy1.transform, TutorialStep.ShootEnemy);
                break;
            case TutorialStep.Unscope:
                // Wait specifically for user to release/toggle OFF the scope button
                if (!scopeBtn.Pressed()) SetStep(TutorialStep.PickAmmo);
                break;
            case TutorialStep.AutoShoot:
                AutoFireCheck();
                break;
            // New Objective Logic
            case TutorialStep.DefuseTask:
                if (tutorialBomb != null)
                {
                    UpdatePath(tutorialBomb.navigationPoint);
                    if (tutorialBomb.isCompleted) SetStep(TutorialStep.CaptureTask);
                }
                break;
            case TutorialStep.CaptureTask:
                if (tutorialZone != null)
                {
                    UpdatePath(tutorialZone.navigationPoint);
                    if (tutorialZone.currentOwner == CaptureZone.ZoneOwner.Player) SetStep(TutorialStep.HuntEnemies);
                }
                break;
            //case TutorialStep.HuntEnemies:
            //    // Pathing to current hunt enemy is handled inside SpawnNextHuntEnemy logic
               // break;
            case TutorialStep.PlantTask:
                if (tutorialPlant != null)
                {
                    UpdatePath(tutorialPlant.navigationPoint);

                    // --- DETECTING COMPLETION FROM THE PLANT SCRIPT ---
                    if (tutorialPlant.isCompleted)
                    {
                        if (tutorialBuildingExplosionVFX) tutorialBuildingExplosionVFX.SetActive(true);
                        SetStep(TutorialStep.Finished);
                    }
                }
                break;
        }
    }

    // --- NEW: Update the Enemy Counter Text ---
    void UpdateEnemyHUD()
    {
        if (remainingEnemiesHUDText == null) return;

        // Hide the text during non-combat steps (Move/Look/PickGun)
        if (currentStep < TutorialStep.Scope || currentStep == TutorialStep.Finished)
        {
            remainingEnemiesHUDText.gameObject.SetActive(false);
        }
        else
        {
            remainingEnemiesHUDText.gameObject.SetActive(true);
            int remaining = totalTutorialEnemies - sessionKills;
            if (remaining < 0) remaining = 0;
            remainingEnemiesHUDText.text = "Enemies Left: " + remaining;
        }
    }// Add this to TutorialManager.cs to fix the BombObjective error
    public void UpdateNavigation(Transform target)
    {
        // This just calls your existing UpdatePath function
        UpdatePath(target);
    }
    // --- NEW: Headshot Tracking ---
    public void TriggerHeadshotUI()
    {
        sessionHeadshots++;
        if (headshotUIObject == null) return;
        if (headshotCoroutine != null) StopCoroutine(headshotCoroutine);
        headshotCoroutine = StartCoroutine(ShowHeadshotRoutine());
    }

    private IEnumerator ShowHeadshotRoutine()
    {
        headshotUIObject.SetActive(true);
        yield return new WaitForSeconds(headshotDisplayTime);
        headshotUIObject.SetActive(false);
    }


    // --- NEW: Helper method to spawn VFX ---
    private void SpawnDeathVFX(Vector3 position)
    {
        if (deathVFXPrefab != null)
        {
            GameObject vfx = Instantiate(deathVFXPrefab, position, Quaternion.identity);
            Destroy(vfx, 3.0f); // Destroy VFX after 3 seconds
        }
    }

    // --- NEW: Helper Coroutine for Deactivation ---
    private IEnumerator DeactivateAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null) obj.SetActive(false);
    }

    public void SetStep(TutorialStep step)
    {
        currentStep = step;
        UpdateEnemyHUD();

        moveUI.SetActive(step == TutorialStep.Move);
        lookUI.SetActive(step == TutorialStep.Look);
        pickGunUI.SetActive(step == TutorialStep.PickGun);
        combatZoneUI.SetActive(step == TutorialStep.GoToCombatZone);
        scopeUI.SetActive(step == TutorialStep.Scope);
        aimUI.SetActive(step == TutorialStep.AimAtEnemy);
        shootUI.SetActive(step == TutorialStep.ShootEnemy);
        unscopeUI.SetActive(step == TutorialStep.Unscope);
        pickAmmoUI.SetActive(step == TutorialStep.PickAmmo);
        autoShootUI.SetActive(step == TutorialStep.AutoShoot);
        openInventoryUI.SetActive(step == TutorialStep.OpenInventory);
        selectWeaponUI.SetActive(step == TutorialStep.SelectWeapon);
        closeInventoryUI.SetActive(step == TutorialStep.CloseInventory);
        defuseUI.SetActive(step == TutorialStep.DefuseTask);
        captureUI.SetActive(step == TutorialStep.CaptureTask);
        plantUI.SetActive(step == TutorialStep.PlantTask);
        huntUI.SetActive(step == TutorialStep.HuntEnemies);

        if (step == TutorialStep.Move) joystick.gameObject.SetActive(true);
        if (step == TutorialStep.Look) trackpad.gameObject.SetActive(true);

        bool showScope = (step >= TutorialStep.Scope && step <= TutorialStep.Unscope) || (step >= TutorialStep.HuntEnemies);
        scopeBtn.gameObject.SetActive(showScope);

        if (step >= TutorialStep.ShootEnemy) shootBtn.gameObject.SetActive(true);
        if (step >= TutorialStep.PickAmmo)
        {
            reloadBtn.gameObject.SetActive(true);
            if (inventoryOpenBtnOnHUD) inventoryOpenBtnOnHUD.SetActive(true);
        }

        switch (step)
        {
            case TutorialStep.Move:
                UpdatePath(gunTrigger.transform);
                break;
            case TutorialStep.GoToCombatZone:
                combatZoneTrigger.SetActive(true);
                UpdatePath(combatZoneTrigger.transform);
                break;
            case TutorialStep.Scope:
                if (pathDrawer) pathDrawer.Stop();
                enemy1.SetActive(true);
                break;
            case TutorialStep.ShootEnemy:
                enemy1.GetComponent<vHealthController>().onDead.AddListener((obj) => {
                    sessionKills++;
                    UpdateEnemyHUD();
                    combatZoneTrigger.SetActive(false);
                    ForcePlayerUnscope();
                    SetStep(TutorialStep.Unscope);
                    SpawnDeathVFX(obj.transform.position);
                    StartCoroutine(DeactivateAfterDelay(obj, 2.0f));
                });
                break;
            case TutorialStep.Unscope:
                Opsive.UltimateCharacterController.UI.CrosshairsMonitor.s_TutorialUnlocked = true;
                var crossUI = FindObjectOfType<Opsive.UltimateCharacterController.UI.CrosshairsMonitor>(true);
                if (crossUI != null) crossUI.gameObject.SetActive(true);
                if (pathDrawer) pathDrawer.Stop();
                break;
            case TutorialStep.PickAmmo:
                ammoPickup.SetActive(true);
                UpdatePath(ammoPickup.transform);
                break;
            case TutorialStep.AutoShoot:
                enemy2.SetActive(true);
                UpdatePath(enemy2.transform);
                break;
            case TutorialStep.OpenInventory:
                if (pathDrawer) pathDrawer.Stop();
                UpdateTutorialGunButtonsUI();
                break;
            // --- UPDATED NAVIGATION FOR OBJECTIVES ---
            case TutorialStep.DefuseTask:
                if (defuseHolder) defuseHolder.SetActive(true);
                if (tutorialBomb)
                {
                    tutorialBomb.gameObject.SetActive(true); // FORCE ACTIVATE
                    UpdatePath(tutorialBomb.navigationPoint);
                }
                break;
            case TutorialStep.CaptureTask:
                if (captureHolder) captureHolder.SetActive(true);
                if (tutorialZone)
                {
                    tutorialZone.gameObject.SetActive(true); // FORCE ACTIVATE
                    UpdatePath(tutorialZone.navigationPoint);
                }
                break;

            case TutorialStep.HuntEnemies:
                SpawnNextHuntEnemy();
                break;

            case TutorialStep.PlantTask:
                if (plantHolder) plantHolder.SetActive(true);
                if (tutorialPlant)
                {
                    tutorialPlant.gameObject.SetActive(true); // FORCE ACTIVATE
                    UpdatePath(tutorialPlant.navigationPoint);
                }
                break;

            case TutorialStep.Finished:
                StartCoroutine(ShowCompletionDelayed());
                break;
        }
    }

    private void ForcePlayerUnscope()
    {
        if (playerObject == null) return;

        var locomotion = playerObject.GetComponent<UltimateCharacterLocomotion>();
        if (locomotion != null)
        {
            // Find the Aim ability and stop it
            var aimAbility = locomotion.GetAbility<Aim>();
            if (aimAbility != null && aimAbility.IsActive)
            {
                locomotion.TryStopAbility(aimAbility);
                Debug.Log("<color=cyan>[Tutorial]</color> Forced Unscope Triggered.");
            }
        }
    }


    #region CUSTOM BUTTON FUNCTIONS (Link these in Inspector)

    public void OPenWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(true);
        MainGameplayPanel.SetActive(false);
        if (currentStep == TutorialStep.OpenInventory) SetStep(TutorialStep.SelectWeapon);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }
    public void OnWeaponSelected()
    {
        if (currentStep == TutorialStep.SelectWeapon) SetStep(TutorialStep.CloseInventory);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    public void ClosedWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(false);
        MainGameplayPanel.SetActive(true);
        Time.timeScale = 1f;

        if (currentStep == TutorialStep.CloseInventory) SetStep(TutorialStep.DefuseTask);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }
    #endregion

    #region Inventory Bypass UI Logic
    public void UpdateTutorialGunButtonsUI()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedGunIndex", 0);

        for (int i = 0; i < weaponButtons.Count; i++)
        {
            // All buttons are unlocked in Tutorial
            bool isOwned = true;
            Button btn = weaponButtons[i].GetComponent<Button>();
            if (btn) btn.interactable = isOwned;

            if (lockIcons != null && i < lockIcons.Length)
            {
                if (lockIcons[i]) lockIcons[i].SetActive(false);
            }

            if (weaponButtons[i].selectionHighlighter != null)
            {
                weaponButtons[i].selectionHighlighter.SetActive(i == selectedIndex);
            }
        }
    }
    #endregion

    #region Sequential Hunt Phase
    void SpawnNextHuntEnemy()
    {
        if (currentHuntIndex < huntEnemies.Length)
        {
            GameObject targetEnemy = huntEnemies[currentHuntIndex];
            targetEnemy.SetActive(true);
            UpdatePath(targetEnemy.transform);
            vHealthController health = targetEnemy.GetComponent<vHealthController>();
            health.onDead.RemoveAllListeners();
            health.onDead.AddListener(OnHuntEnemyKilled);
        }
        else
        {
            // --- FIXED: After Hunt, go to Plant ---
            SetStep(TutorialStep.PlantTask);
        }
    }

    void OnHuntEnemyKilled(GameObject victim)
    {
        sessionKills++; // <--- Track Kill
        UpdateEnemyHUD(); // <--- Update Count
        currentHuntIndex++;
        Destroy(victim, 2.5f);
        SpawnNextHuntEnemy();
    }
    #endregion

    void UpdatePath(Transform target)
    {
        if (pathDrawer != null && target != null)
        {
            pathDrawer.destination = target;
            // Wake up the Navmesh drawer so it recalculates immediately
            pathDrawer.Draw();
        }
    }

    void AutoFireCheck()
    {
        // Transition when enemy 2 dies
        enemy2.GetComponent<vHealthController>().onDead.AddListener((obj) => {
            if (currentStep == TutorialStep.AutoShoot)
            {
                sessionKills++; // <--- Track Kill
                UpdateEnemyHUD(); // <--- Update Count
                SetStep(TutorialStep.OpenInventory);
                // VFX and Deactivation
                SpawnDeathVFX(obj.transform.position);
                StartCoroutine(DeactivateAfterDelay(obj, 2.0f));
            }
        });
    }

    // --- UPDATED: Show Completion with Stats ---
    IEnumerator ShowCompletionDelayed()
    {
        yield return new WaitForSeconds(completionDelay);

        //// 2. SHOW THE INTERSTITIAL AD
        //if (show_ads.instance != null)
        //{
        //    Debug.Log("<color=yellow>[Tutorial]</color> Showing Interstitial Ad before Completion UI.");
        //    show_ads.instance.ShowMain_Inter();
        //}


        // 1. Calculate Rewards
        int hsTotal = sessionHeadshots * coinsPerHeadshot;
        int killTotal = sessionKills * coinsPerKill;
        int objTotal = coinsPerObjective;
        int grandTotal = hsTotal + killTotal + objTotal;

        // 2. Set UI Text
        if (headshotStatText) headshotStatText.text = hsTotal.ToString();
        if (totalKillStatText) totalKillStatText.text = killTotal.ToString();
        if (reviveStatText) reviveStatText.text = "0";
        if (objectiveStatText) objectiveStatText.text = objTotal.ToString();
        if (totalRewardStatText) totalRewardStatText.text = grandTotal.ToString();

        // 3. Save to PlayerPrefs
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + grandTotal);
        PlayerPrefs.SetInt("TutorialCompleted", 1);
        PlayerPrefs.Save();

        completionPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    #region Interaction Callbacks
    public void OnGunTriggered() { if (currentStep == TutorialStep.PickGun || currentStep == TutorialStep.Look) SetStep(TutorialStep.GoToCombatZone); }
    public void OnCombatZoneEntered() { if (currentStep == TutorialStep.GoToCombatZone) SetStep(TutorialStep.Scope); }
    public void OnAmmoPicked() { if (currentStep == TutorialStep.PickAmmo) SetStep(TutorialStep.AutoShoot); }
    #endregion
    // 1. SKIP TUTORIAL (Call this from a 'Skip' button on the UI anytime)
    public void SkipTutorial()
    {
        Debug.Log("Tutorial Skipped! Rewarding 750 coins.");

        // FIX: Ensure crosshairs are unlocked for the rest of the game
        Opsive.UltimateCharacterController.UI.CrosshairsMonitor.s_TutorialUnlocked = true;

        // 1. FETCH current coins and ADD 750

        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + 750);

        Debug.Log("Tutorial Skipped!");
        PlayerPrefs.SetInt("TutorialCompleted", 1);
        if (tutorialLoadingPanel != null) tutorialLoadingPanel.SetActive(true);
        SceneManager.LoadScene("MainMenu");
        PlayerPrefs.Save();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void RewardedVideoSkipTutorial()
    {
        MediationManager.Instance.ShowAdmobRewardedVideo(1);
    }
    // 2. COMPLETE TUTORIAL (Call this from the 'Complete' button at the end)
    public void CompleteTutorial()
    {
        Debug.Log("Tutorial Officially Completed!");
        // FIX: Ensure crosshairs are unlocked
        Opsive.UltimateCharacterController.UI.CrosshairsMonitor.s_TutorialUnlocked = true;
        PlayerPrefs.SetInt("TutorialCompleted", 1);

        PlayerPrefs.Save();

        if (tutorialLoadingPanel != null) tutorialLoadingPanel.SetActive(true);
        SceneManager.LoadScene("MainMenu");
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    // 3. RESTART TUTORIAL (Call this from the 'Restart' button at the end)
    public void RestartTutorial()
    {
        Debug.Log("Restarting Tutorial...");
        // We don't save PlayerPrefs here because they want to try again
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if(AudioManager.Instance!= null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    void CheckAimingAtTarget(Transform target, TutorialStep next)
    {
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.transform.IsChildOf(target)) SetStep(next);
        }
    }
}