using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Camera;
using Invector;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.Shared.Inventory;
using Opsive.Shared.Audio;

[System.Serializable]
public class LevelData
{
    public string levelLabel = "Level 01";
    public Transform playerSpawnPoint;
    public List<GameObject> enemyPrefabs;
    public int enemiesToSpawnCount = 5;

    // --- NEW: The Parent object holding Bomb/Zones for THIS level ---
    public GameObject levelAssetContainer;

    // --- FIX 1: Added level-specific objectives here ---
    public List<ObjectiveBase> levelObjectives = new List<ObjectiveBase>();
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Global Player Settings")]
    public GameObject playerPrefab;

    [Header("Instruction UI")] // <--- NEW
    public GameObject objectiveInstructionPanel;
    public Text objectiveInstructionText;


    [Header("Global Mission HUD")]
    public GameObject globalProgressContainer; // The parent of the bar
    public Image globalProgressBar;
    public Text globalProgressText; // e.g., "DEFUSING..." or "CAPTURING..."

    public GameObject notificationTextParent; // Parent for "Zone Captured" / "Lost"
    public Text notificationText;


    // --- FIX 2: Added the active objectives list here ---
    [Header("Current Level Objectives")]
    public List<ObjectiveBase> currentObjectives = new List<ObjectiveBase>();

    [Header("Generic Enemy Spawns")]
    public List<Transform> globalEnemySpawnPositions = new List<Transform>();

    [Header("Headshot System")]
    public GameObject headshotUIObject; // The Image/UI element on your Canvas
    public float headshotDisplayTime = 1.5f;
    public int headshotBonusCash = 50; // Optional extra reward
    private Coroutine headshotCoroutine;


    [Header("Victory Stats UI References")]
    public Text reviveStatText;
    public Text headshotStatText;
    public Text totalKillStatText;
    public Text objectiveStatText;
    public Text totalRewardStatText;

    [Header("Coin Rewards Settings")]
    public int coinsPerHeadshot = 20;
    public int coinsPerKill = 50;
    public int coinsPerObjective = 200;
    public int coinsPerRevive = 50; // Visible in your image


    [Header("Timing Configuration")]
    public float levelCompleteDelay = 2.5f; // <--- NEW: Adjustable delay for win panel
    public float bodyDestroyDelay = 3.0f;   // <--- Delay before removing dead bodies


    [Header("UI References")]
    public GameObject MainGameplayPanel;
    public GameObject failPanel;
    public GameObject completePanel;
    public GameObject nextloadingpanel;
    public GameObject restartloadingpanel;
    public GameObject homeloadingpanel;
    public GameObject pausePanel;
    public Text enemiesLeftText;
    public Text levelNumberDisplay;
    public GameObject Weapon_Selector_Panel;


    //[Header("Periodic Ads Settings")]
    //public GameObject adWarningPanel;      // The panel that says "Ads in..."
    //public Text adCountdownText;           // The text component showing 3, 2, 1
    //public float adInterval = 120f;        // Show ads every 2 minutes
    //private float currentAdTimer = 0f;
    //private bool isShowingAdSequence = false;


    [Header("Levels Configuration")]
    public List<LevelData> levels = new List<LevelData>();

    //[Header("Gun Selection (In-Game)")]
    //public List<Button> gameplayGunButtons = new List<Button>();
    //public GameObject[] lockIcons;
    [Header("Gun Selection (In-Game)")]
    public List<WeaponSelector> weaponButtons = new List<WeaponSelector>();
    public GameObject[] lockIcons;

    private int currentLevelIndex = 0;
    private int aliveEnemyCount;
    private bool isGameOver = false;
    private bool isPaused = false;
    private string activeModeID;
    private GameObject spawnedPlayer;


    private int sessionHeadshots = 0;
    private int sessionKills = 0;
    private int sessionRevives = 0; // Increment this if you have a revive system


    void Awake()
    {
        Instance = this;
        activeModeID = PlayerPrefs.GetString("ActiveModeID", "DefaultMode");
        int progress = PlayerPrefs.GetInt(activeModeID + "_SavedLevelIndex", 0);
        currentLevelIndex = PlayerPrefs.GetInt(activeModeID + "_SelectedLevel", progress);
    }

    void Start()
    {
        MainGameplayPanel.SetActive(true);
        //if (adWarningPanel) adWarningPanel.SetActive(false);
        if (failPanel) failPanel.SetActive(false);
        if (completePanel) completePanel.SetActive(false);
        if (Weapon_Selector_Panel) Weapon_Selector_Panel.SetActive(false);

        if (globalProgressContainer) globalProgressContainer.SetActive(false);
        if (notificationTextParent) notificationTextParent.SetActive(false);

        if (objectiveInstructionPanel) objectiveInstructionPanel.SetActive(true);

        InitializeLevel();
        UpdateGunButtonsUI();
        // EQUIP THE SAVED GUN IMMEDIATELY
        StartCoroutine(EquipStartingGunDelayed());
    }

    //void Update()
    //{

    //    if (isGameOver || isPaused || isShowingAdSequence) return;

    //    // --- Ad Timer Logic ---
    //    currentAdTimer += Time.deltaTime;
    //    if (currentAdTimer >= adInterval)
    //    {
    //        StartCoroutine(AdCountdownSequence());
    //    }
    //}

    //IEnumerator AdCountdownSequence()
    //{
    //    isShowingAdSequence = true;
    //    currentAdTimer = 0f;

    //    if (adWarningPanel != null)
    //    {
    //        adWarningPanel.SetActive(true);

    //        // Countdown with String
    //        for (int i = 3; i > 0; i--)
    //        {
    //            if (adCountdownText)
    //            {
    //                // This will show: "Showing ads in 3...", "Showing ads in 2...", etc.
    //                adCountdownText.text = "Showing ads in " + i + "...";
    //            }
    //            yield return new WaitForSeconds(1f);
    //        }

    //        adWarningPanel.SetActive(false);
    //    }

    //    // Show the Interstitial
    //    if (show_ads.instance != null)
    //    {
    //        show_ads.instance.ShowGame_Inter();
    //    }

    //    isShowingAdSequence = false;
    //}// Add this function to your Manager


    public void _BuyInAppProducts(string productname)
    {
        InApp_Manager.instance_.Buy_Products(productname);
        if(AudioManager.Instance!= null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void RefillPlayerAmmo()
    {
        if (spawnedPlayer == null) return;

        // 1. Get the Inventory component
        var inventory = spawnedPlayer.GetComponent<Opsive.UltimateCharacterController.Inventory.Inventory>();
        if (inventory == null) return;

        // 2. Define our target amount for reserve ammo
        int targetAmount = 100;

        // 3. Get all identifiers (Guns and Ammo)
        var itemIdentifiers = inventory.GetAllItemIdentifiers();

        foreach (var itemIdentifier in itemIdentifiers)
        {
            if (itemIdentifier == null) continue;

            // 4. CHECK current amount
            int currentAmount = inventory.GetItemIdentifierAmount(itemIdentifier);

            // 5. Only refill if it's ammo (amount is usually 0 or more) 
            // and only if we are below our target
            if (currentAmount < targetAmount)
            {
                // We only want to refill things that are "Consumable" (Ammo), 
                // not the Gun itself (Guns usually have an amount of 1).
                // This prevents the script from trying to give you 100 copies of the Gun.
                if (currentAmount != 1)
                {
                    int amountToAdd = targetAmount - currentAmount;
                    inventory.Pickup(itemIdentifier, amountToAdd, -1, true, true);

                    // Use .ToString() instead of .name to fix the error
                    Debug.Log($"<color=green>[Ammo]</color> Refilled {itemIdentifier.ToString()} by {amountToAdd} units.");
                }
            }
        }
    }
    IEnumerator EquipStartingGunDelayed()
    {
        // Wait a brief moment for Opsive Inventory to initialize
        yield return new WaitForEndOfFrame();

        int savedGun = PlayerPrefs.GetInt("SelectedGunIndex", 0);

        if (savedGun < weaponButtons.Count)
        {
            // Force immediate equip on start
            weaponButtons[savedGun].EquipThisWeapon(true); // --- NEW: Refill ammo immediately after equipping ---
            yield return new WaitForSeconds(0.1f); // Short wait for weapon to register
            RefillPlayerAmmo();
        }

        UpdateGunButtonsUI();
    }
    public void UpdateGunButtonsUI()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedGunIndex", 0);

        for (int i = 0; i < weaponButtons.Count; i++)
        {
            // 1. Check Ownership (Gun 0 is always free)
            bool isOwned = (i == 0) || (PlayerPrefs.GetInt("GunOwned_" + i, 0) == 1);

            // 2. Set Button Interactivity
            Button btn = weaponButtons[i].GetComponent<Button>();
            if (btn) btn.interactable = isOwned;

            // 3. Show/Hide Lock Icons
            if (lockIcons != null && i < lockIcons.Length)
            {
                lockIcons[i].SetActive(!isOwned);
            }

            // 4. Update Highlighter
            if (weaponButtons[i].selectionHighlighter != null)
            {
                weaponButtons[i].selectionHighlighter.SetActive(i == selectedIndex);
            }
        }
    }

    public void TriggerHeadshotUI()
    {
        sessionHeadshots++; // Track the headshot for the end screen
        if (headshotUIObject == null)
        {
            return;
        }

        StopAllCoroutines(); // Reset any existing headshot UI timer
        StartCoroutine(ShowHeadshotRoutine());
    }

    private IEnumerator ShowHeadshotRoutine()
    {
        Debug.Log("[GameManager] Showing Headshot Image");
        headshotUIObject.SetActive(true);
        yield return new WaitForSeconds(headshotDisplayTime);
        headshotUIObject.SetActive(false);
        Debug.Log("[GameManager] Hiding Headshot Image");
    }

    void InitializeLevel()
    {
        // --- STEP 1: Deactivate ALL Level Containers first ---
        // This prevents Level 1 Bomb from ticking while you are in Level 2
        foreach (var level in levels)
        {
            if (level.levelAssetContainer != null)
            {
                level.levelAssetContainer.SetActive(false);
            }
        }

        if (currentLevelIndex >= levels.Count) return;

        LevelData data = levels[currentLevelIndex];
        if (levelNumberDisplay) levelNumberDisplay.text = data.levelLabel;

        // --- STEP 3: Activate ONLY this level's container ---
        if (data.levelAssetContainer != null)
        {
            data.levelAssetContainer.SetActive(true);
        }

        // --- FIX 3: Initialize Objectives for this level ---
        currentObjectives.Clear();
        foreach (var obj in data.levelObjectives)
        {
            if (obj != null) currentObjectives.Add(obj);
        }

        if (playerPrefab != null && data.playerSpawnPoint != null)
        {
            spawnedPlayer = Instantiate(playerPrefab, data.playerSpawnPoint.position, data.playerSpawnPoint.rotation);
            CameraController cameraController = FindObjectOfType<CameraController>();
            if (cameraController != null) cameraController.Character = spawnedPlayer;
            EventHandler.RegisterEvent<Vector3, Vector3, GameObject>(spawnedPlayer, "OnDeath", OnPlayerDeath);
        }
        SpawnLevelEnemies(data);
        // --- NEW: INITIAL INSTRUCTION UPDATE ---
        UpdateObjectiveInstruction();

    }

    void SpawnLevelEnemies(LevelData data)
    {
        aliveEnemyCount = data.enemiesToSpawnCount;
        UpdateEnemyText();

        List<Transform> availableSpots = new List<Transform>(globalEnemySpawnPositions);

        for (int i = 0; i < data.enemiesToSpawnCount; i++)
        {
            if (availableSpots.Count == 0) break;
            int spotIndex = Random.Range(0, availableSpots.Count);
            Transform chosenSpot = availableSpots[spotIndex];
            availableSpots.RemoveAt(spotIndex);

            GameObject enemyPrefab = data.enemyPrefabs[Random.Range(0, data.enemyPrefabs.Count)];
            GameObject enemyInstance = Instantiate(enemyPrefab, chosenSpot.position, chosenSpot.rotation);

            vHealthController health = enemyInstance.GetComponent<vHealthController>();
            if (health != null) health.onDead.AddListener(OnEnemyKilled);
        }
    }
    public void ShowNotification(string message, Color textColor)
    {
        if (notificationText)
        {
            notificationText.text = message;
            notificationText.color = textColor;
            StopCoroutine("NotificationRoutine");
            StartCoroutine("NotificationRoutine");
        }
    }

    IEnumerator NotificationRoutine()
    {
        notificationTextParent.SetActive(true);
        yield return new WaitForSeconds(3f);
        notificationTextParent.SetActive(false);
    }
    public void PauseGame()
    {
        if (isGameOver) return;
        isPaused = true;
        MainGameplayPanel.SetActive(false);
        pausePanel.SetActive(true);
        Time.timeScale = 0;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        MainGameplayPanel.SetActive(true);
        Time.timeScale = 1;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        if (show_ads.instance != null)
        {
            show_ads.instance.ShowGame_Inter();
        }
    }

    //private void OnEnemyKilled(GameObject enemyObj)
    //{
    //    sessionKills++; // Track the kill for the end screen
    //    aliveEnemyCount--;
    //    UpdateEnemyText();

    //    Destroy(enemyObj, 1.5f);

    //    // Note: Appreciation is now triggered by the Bridge script attached to the enemy!

    //    //if (aliveEnemyCount <= 0)
    //    //{
    //    //    StartCoroutine(DelayedLevelComplete());
    //    //}
    //    // CHANGE: Instead of winning here, we call a new function
    //    CheckMissionStatus();
    //}




    // --- FIX 4: Central Mission brain ---

    // --- NEW: SMART INSTRUCTION LOGIC ---
    public void UpdateObjectiveInstruction()
    {
        if (objectiveInstructionText == null) return;

        string finalInstruction = "";

        // 1. Check for Enemies
        if (aliveEnemyCount > 0)
        {
            finalInstruction = "Eliminate Enemies: " + aliveEnemyCount;
        }

        // 2. Check for incomplete objectives
        string taskMessage = "";
        foreach (var obj in currentObjectives)
        {
            if (obj != null && !obj.IsTaskDone())
            {
                // If we already have "Eliminate Enemies", add an "&"
                if (finalInstruction != "") taskMessage = " & " + obj.objectiveName;
                else taskMessage = obj.objectiveName;

                break; // Just show the first incomplete task for clarity
            }
        }

        finalInstruction += taskMessage;

        // 3. Update the UI
        if (string.IsNullOrEmpty(finalInstruction))
        {
            objectiveInstructionText.text = "Mission Objectives Completed!";
        }
        else
        {
            objectiveInstructionText.text = finalInstruction;
        }
    }

    public void CheckMissionStatus()
    {
        if (isGameOver) return;

        // --- NEW: Update text whenever a status check happens ---
        UpdateObjectiveInstruction();

        bool enemiesClear = (aliveEnemyCount <= 0);
        bool objectivesClear = true;

        foreach (var obj in currentObjectives)
        {
            if (obj != null && !obj.IsTaskDone())
            {
                objectivesClear = false;
                break;
            }
        }

        if (enemiesClear && objectivesClear)
        {
            StartCoroutine(DelayedLevelComplete());
        }

    }

    public void OPenWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(true);
        MainGameplayPanel.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void ClosedWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(false);
        MainGameplayPanel.SetActive(true);
        Time.timeScale = 1f;
        // --- NEW: Every time the selector is closed, make sure the gun has ammo ---
        RefillPlayerAmmo();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    IEnumerator DelayedLevelComplete()
    {
        if (isGameOver) yield break;
        isGameOver = true;

        
        // 1. Calculate Rewards
        int hsCoins = sessionHeadshots * coinsPerHeadshot;
        int killCoins = sessionKills * coinsPerKill;
        int reviveCoins = sessionRevives * coinsPerRevive;
        int objectiveCoins = coinsPerObjective;
        int grandTotal = hsCoins + killCoins + reviveCoins + objectiveCoins;

        // 2. Display Stats on UI
        if (headshotStatText) headshotStatText.text = hsCoins.ToString();
        if (totalKillStatText) totalKillStatText.text = killCoins.ToString();
        if (reviveStatText) reviveStatText.text = reviveCoins.ToString();
        if (objectiveStatText) objectiveStatText.text = objectiveCoins.ToString();
        if (totalRewardStatText) totalRewardStatText.text = grandTotal.ToString();

        // 3. Save Data to PlayerPrefs
        int currentBalance = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentBalance + grandTotal);

        // Save progress immediately
        int savedProgress = PlayerPrefs.GetInt(activeModeID + "_SavedLevelIndex", 0);
        if (currentLevelIndex + 1 > savedProgress)
        {
            PlayerPrefs.SetInt(activeModeID + "_SavedLevelIndex", currentLevelIndex + 1);
            PlayerPrefs.Save();
        }

        // Wait before showing UI
        yield return new WaitForSeconds(levelCompleteDelay);
        if (show_ads.instance != null)
        {
            show_ads.instance.ShowGame_Inter();
        }
        if (completePanel) completePanel.SetActive(true);


        //UnlockCursor();
    }

    private void OnPlayerDeath(Vector3 position, Vector3 force, GameObject attacker)
    {
        if (isGameOver) return;
        isGameOver = true;
        StartCoroutine(ShowFailPanelDelayed());
    }

    IEnumerator ShowFailPanelDelayed()
    {
        yield return new WaitForSeconds(1f);
        if (failPanel) failPanel.SetActive(true);
    }

    void UpdateEnemyText()
    {
        if (enemiesLeftText) enemiesLeftText.text = "Enemies Left: " + aliveEnemyCount;
    }

    public void RestartLevel()
    {
        restartloadingpanel.SetActive(true);
        if(show_ads.instance!= null)
        {
            show_ads.instance.ShowGame_Inter();
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void GoHome()
    {
        homeloadingpanel.SetActive(true);
        if (show_ads.instance != null)
        {
            show_ads.instance.ShowGame_Inter();
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    // --- FIX 5: Call by Bomb if it explodes ---
    public void TriggerFail()
    {
        if (isGameOver) return;
        isGameOver = true;
        StartCoroutine(ShowFailPanelDelayed());
    }

    private void OnEnemyKilled(GameObject enemyObj)
    {
        sessionKills++;
        aliveEnemyCount--;
        UpdateEnemyText();

        // --- NEW: Update instruction when count changes ---
        UpdateObjectiveInstruction();

        Destroy(enemyObj, 1.5f);
        CheckMissionStatus(); // Check if we won
    }
    public void LoadNextLevel()
    {
        int nextLevel = currentLevelIndex + 1;
        if (nextLevel < levels.Count)
        {
            PlayerPrefs.SetInt(activeModeID + "_SelectedLevel", nextLevel);
            nextloadingpanel.SetActive(true);
        }
        else
        {
            homeloadingpanel.SetActive(true);
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    private void OnDestroy()
    {
        if (spawnedPlayer != null)
            EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>(spawnedPlayer, "OnDeath", OnPlayerDeath);
    }
}