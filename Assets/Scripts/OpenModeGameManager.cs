using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using Invector;
using Invector.vCharacterController;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.Shared.Inventory;
using Opsive.Shared.Audio;

[System.Serializable]
public class MissionEvent
{
    public int triggerAfterKillCount; // e.g., Set to 2 to trigger after the 2nd enemy dies
    public ObjectiveBase objectiveToActivate;
    public GameObject objectiveContainer; // The Parent object holding the assets
    [TextArea] public string hintMessage; // e.g., "New Objective: Plant the Bomb!"
}

public class OpenModeGameManager : MonoBehaviour
{
    public static OpenModeGameManager Instance;

    public List<MissionEvent> missionEvents = new List<MissionEvent>();
    private List<ObjectiveBase> activeObjectives = new List<ObjectiveBase>();
    public List<ObjectiveBase> currentObjectives = new List<ObjectiveBase>();

    private ObjectiveBase currentBlockingObjective; // The objective we are currently navigating to

    [Header("Mission Configuration")]
    public GameObject[] enemyPrefabs;
    public Transform[] sequentialSpawnPoints;

    [Header("Navigation")]
    public NavmeshPathDraw pathDrawer;
    public GameObject playerObject;

    [Header("UI Panels & HUD")]
    public GameObject mainGameplayHUD;
    public GameObject pausePanel;
    public GameObject missionCompletePanel;
    public GameObject Weapon_Selector_Panel;
    public GameObject missionFailPanel;
    public GameObject restartloading;
    public GameObject GoHomeloading;


    [Header("Global Mission HUD")]
    public GameObject globalProgressContainer; // The parent of the bar
    public Image globalProgressBar;
    public Text globalProgressText; // e.g., "DEFUSING..." or "CAPTURING..."

    //public GameObject notificationTextParent; // Parent for "Zone Captured" / "Lost"
    //public Text notificationText;


    [Header("Periodic Ads Settings")]
    public GameObject adWarningPanel;
    public GameObject VipMembershippanel;
    public Text adCountdownText;
    public float adInterval = 120f;
    private float currentAdTimer = 0f;
    private bool isShowingAdSequence = false;

    [Header("Gun Selection (In-Game)")]
    public List<WeaponSelector> weaponButtons = new List<WeaponSelector>();
    public GameObject[] lockIcons;

    [Header("Texts")]
    public Text currencyText;
    public Text objectiveText;
    public Text remainingEnemiesText;

    [Header("Headshot System")]
    public GameObject headshotUIObject;
    public float headshotDisplayTime = 1.5f;
    public int headshotBonusCash = 50;

    [Header("Timing & Rewards")]
    public float panelDisplayDelay = 2.5f;
    public int cashPerKill = 100;
    public int gemsPerKill = 10;

    private int currentSpawnIndex = 0;
    private GameObject currentActiveEnemy;
    private bool isMissionOver = false;
    private bool isPaused = false;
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
    public int coinsPerRevive = 50;

    private int sessionHeadshots = 0;
    private int sessionKills = 0;
    private int sessionRevives = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1;
        if (globalProgressContainer) globalProgressContainer.SetActive(false);

        foreach (var evt in missionEvents)
        {
            if (evt.objectiveContainer) evt.objectiveContainer.SetActive(false);
            if (evt.objectiveToActivate) evt.objectiveToActivate.gameObject.SetActive(false);
        }

        foreach (var obj in currentObjectives) { if (obj != null) activeObjectives.Add(obj); }

        if (playerObject == null) playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
            EventHandler.RegisterEvent<Vector3, Vector3, GameObject>(playerObject, "OnDeath", OnPlayerDeath);

        SpawnEnemyAtCurrentPoint();
        UpdateMissionStatusText();
        StartCoroutine(EquipStartingGunDelayed());
    }
    void Update()
    {
        if (isMissionOver || isPaused || isShowingAdSequence) return;

        currentAdTimer += Time.deltaTime;
        if (currentAdTimer >= adInterval)
        {
            StartCoroutine(AdCountdownSequence());
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }
    public void BuyInappProducts(string productname)
    {
        InApp_Manager.instance_.Buy_Products(productname);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    IEnumerator AdCountdownSequence()
    {
        isShowingAdSequence = true;
        currentAdTimer = 0f;
        string vip = PlayerPrefs.GetString("Show_subpanelingame", "0");
        int isboughtvip = PlayerPrefs.GetInt("vipmemebershipboughts", 0);
        if (adWarningPanel != null)
        {
            adWarningPanel.SetActive(true);
            for (int i = 3; i > 0; i--)
            {
                if (adCountdownText) adCountdownText.text = "Showing ads in " + i + "...";
                yield return new WaitForSeconds(1f);
            }
            adWarningPanel.SetActive(false);
        }
        if(vip == "1" && isboughtvip != 1)
        {
            VipMembershippanel.SetActive(true);
        }    
        else
        {
            if (show_ads.instance != null) show_ads.instance.ShowGame_Inter();
            isShowingAdSequence = false;
        }
    }

    public void CloseVIPMemeberShip()
    {
        VipMembershippanel.SetActive(false);
        mainGameplayHUD.SetActive(true);
        if (show_ads.instance != null) show_ads.instance.ShowGame_Inter();
        isShowingAdSequence = false;
        if(AudioManager.Instance!= null)
        {
            AudioManager.Instance.PlayButtonClick();
        }    
    }
    #region Mission Logic (Updated)
    // NEW: The core logic to update the single UI text
    public void UpdateMissionStatusText()
    {
        if (remainingEnemiesText == null) return;

        // PRIORITY 1: If an objective is active and NOT done, show that name
        if (currentBlockingObjective != null && !currentBlockingObjective.IsTaskDone())
        {
            remainingEnemiesText.text = currentBlockingObjective.objectiveName;
            return;
        }

        // PRIORITY 2: Show how many enemies are left in the sequence
        int totalTargets = sequentialSpawnPoints.Length;
        int remaining = totalTargets - currentSpawnIndex;

        if (remaining > 0)
            remainingEnemiesText.text = "Eliminate Enemies: " + remaining;
        else
            remainingEnemiesText.text = "All Targets Eliminated";
    }

    public void OnEnemyKilled(GameObject victim)
    {
        if (isMissionOver) return;

        sessionKills++;
        currentSpawnIndex++; // This updates the count for the next call
        Destroy(victim, 2.5f);

        CheckAndTriggerEvents(); // Might set currentBlockingObjective

        // If no objective popped up, we can spawn the next enemy
        if (currentBlockingObjective == null && currentSpawnIndex < sequentialSpawnPoints.Length)
        {
            StartCoroutine(NextTargetSequence());
        }

        UpdateMissionStatusText(); // Refresh the text
        CheckMissionStatus();
    }

    private void CheckAndTriggerEvents()
    {
        foreach (var evt in missionEvents)
        {
            // Trigger based on how many enemies have been killed/processed
            if (currentSpawnIndex == evt.triggerAfterKillCount)
            {
                if (evt.objectiveToActivate != null && !activeObjectives.Contains(evt.objectiveToActivate))
                {
                    if (evt.objectiveContainer) evt.objectiveContainer.SetActive(true);
                    evt.objectiveToActivate.gameObject.SetActive(true);

                    activeObjectives.Add(evt.objectiveToActivate);
                    currentBlockingObjective = evt.objectiveToActivate;

                    if (evt.objectiveToActivate.navigationPoint != null)
                        UpdateNavigation(evt.objectiveToActivate.navigationPoint);

                    UpdateMissionStatusText();
                }
            }
        }
    }

    public void CheckMissionStatus()
    {
        if (isMissionOver) return;

        bool enemiesClear = (currentSpawnIndex >= sequentialSpawnPoints.Length);
        bool objectivesClear = true;

        foreach (var obj in activeObjectives)
        {
            if (obj != null && !obj.IsTaskDone()) objectivesClear = false;
            else if (obj == currentBlockingObjective)
            {
                currentBlockingObjective = null; // Unblock
                UpdateMissionStatusText();

                if (currentSpawnIndex < sequentialSpawnPoints.Length)
                    SpawnEnemyAtCurrentPoint();
            }
        }

        if (enemiesClear && objectivesClear) StartCoroutine(DelayedMissionComplete());
    }


    public void TriggerFail()
    {
        if (isMissionOver) return;
        StartCoroutine(DelayedMissionFail());
    }

    IEnumerator NextTargetSequence()
    {
        if (pathDrawer != null) pathDrawer.Stop();
        yield return new WaitForSeconds(1.5f);
        SpawnEnemyAtCurrentPoint();
    }

    void SpawnEnemyAtCurrentPoint()
    {
        if (isMissionOver || currentSpawnIndex >= sequentialSpawnPoints.Length) return;

        // BLOCKING: Don't spawn enemy if player must do an objective first
        if (currentBlockingObjective != null && !currentBlockingObjective.IsTaskDone())
            return;

        GameObject prefabToSpawn = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Transform targetPoint = sequentialSpawnPoints[currentSpawnIndex];
        currentActiveEnemy = Instantiate(prefabToSpawn, targetPoint.position, targetPoint.rotation);

        var health = currentActiveEnemy.GetComponent<vHealthController>();
        if (health != null) health.onDead.AddListener(OnEnemyKilled);

        // Set NavMesh to Enemy
        UpdateNavigation(currentActiveEnemy.transform);

        UpdateObjectiveUI();
        //UpdateRemainingUI();
    }
    public void UpdateNavigation(Transform target)
    {
        if (pathDrawer != null && target != null)
        {
            pathDrawer.destination = target;
            pathDrawer.recalculatePath = true;
            pathDrawer.Draw();
        }
    }

    #endregion

    #region Standard Functionalities (Ads, Ammo, UI, Pause)

    public void RefillPlayerAmmo()
    {
        if (playerObject == null) return;
        var inventory = playerObject.GetComponent<Opsive.UltimateCharacterController.Inventory.Inventory>();
        if (inventory == null) return;
        int targetAmount = 100;
        var itemIdentifiers = inventory.GetAllItemIdentifiers();
        foreach (var itemIdentifier in itemIdentifiers)
        {
            if (itemIdentifier == null) continue;
            int currentAmount = inventory.GetItemIdentifierAmount(itemIdentifier);
            if (currentAmount < targetAmount && currentAmount != 1)
            {
                int amountToAdd = targetAmount - currentAmount;
                inventory.Pickup(itemIdentifier, amountToAdd, -1, true, true);
            }
        }
    }

    public void OPenWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(true);
        mainGameplayHUD.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    public void ClosedWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(false);
        mainGameplayHUD.SetActive(true);
        Time.timeScale = 1f;
        RefillPlayerAmmo();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    IEnumerator EquipStartingGunDelayed()
    {
        yield return new WaitForEndOfFrame();
        int savedGun = PlayerPrefs.GetInt("SelectedGunIndex", 0);
        if (savedGun < weaponButtons.Count) weaponButtons[savedGun].EquipThisWeapon(true);
        yield return new WaitForSeconds(0.1f);
        RefillPlayerAmmo();
        UpdateGunButtonsUI();
    }

    public void UpdateGunButtonsUI()
    {
        int selectedIndex = PlayerPrefs.GetInt("SelectedGunIndex", 0);
        for (int i = 0; i < weaponButtons.Count; i++)
        {
            bool isOwned = (i == 0) || (PlayerPrefs.GetInt("GunOwned_" + i, 0) == 1);
            Button btn = weaponButtons[i].GetComponent<Button>();
            if (btn) btn.interactable = isOwned;
            if (lockIcons != null && i < lockIcons.Length) lockIcons[i].SetActive(!isOwned);
            if (weaponButtons[i].selectionHighlighter != null)
                weaponButtons[i].selectionHighlighter.SetActive(i == selectedIndex);
        }
    }

    public void PauseGame()
    {
        if (isMissionOver) return;
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel) pausePanel.SetActive(true);
        if (mainGameplayHUD) mainGameplayHUD.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel) pausePanel.SetActive(false);
        if (mainGameplayHUD) mainGameplayHUD.SetActive(true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        if (show_ads.instance != null) show_ads.instance.ShowGame_Inter();
    }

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


    //public void ShowNotification(string message, Color textColor)
    //{
    //    if (notificationText)
    //    {
    //        notificationText.text = message;
    //        notificationText.color = textColor;
    //        StopCoroutine("NotificationRoutine");
    //        StartCoroutine("NotificationRoutine");
    //    }
    //}

    //IEnumerator NotificationRoutine()
    //{
    //    notificationTextParent.SetActive(true);
    //    yield return new WaitForSeconds(3f);
    //    notificationTextParent.SetActive(false);
    //}

    void AddRewards()
    {
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        int currentGems = PlayerPrefs.GetInt("PlayerGems", 100);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + cashPerKill);
        PlayerPrefs.SetInt("PlayerGems", currentGems + gemsPerKill);
        PlayerPrefs.Save();
        UpdateCurrencyUI();
    }

    void UpdateCurrencyUI() { if (currencyText) currencyText.text = "CASH: " + PlayerPrefs.GetInt("PlayerCoins") + " | GEMS: " + PlayerPrefs.GetInt("PlayerGems"); }
    void UpdateObjectiveUI() { if (objectiveText) objectiveText.text = "TARGET: " + (currentSpawnIndex + 1) + " / " + sequentialSpawnPoints.Length; }
    //void UpdateRemainingUI() { if (remainingEnemiesText) { int remaining = sequentialSpawnPoints.Length - currentSpawnIndex; remainingEnemiesText.text = "Enemies Left: " + (remaining < 0 ? 0 : remaining); } }

    IEnumerator DelayedMissionComplete()
    {
        isMissionOver = true;
        if (pathDrawer != null) pathDrawer.Stop();
        int hsTotal = sessionHeadshots * coinsPerHeadshot;
        int killTotal = sessionKills * coinsPerKill;
        int reviveTotal = sessionRevives * coinsPerRevive;
        int grandTotal = hsTotal + killTotal + reviveTotal + coinsPerObjective;

        if (headshotStatText) headshotStatText.text = hsTotal.ToString();
        if (totalKillStatText) totalKillStatText.text = killTotal.ToString();
        if (reviveStatText) reviveStatText.text = reviveTotal.ToString();
        if (objectiveStatText) objectiveStatText.text = coinsPerObjective.ToString();
        if (totalRewardStatText) totalRewardStatText.text = grandTotal.ToString();

        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + grandTotal);
        PlayerPrefs.Save();

        yield return new WaitForSeconds(panelDisplayDelay);
        if (missionCompletePanel) missionCompletePanel.SetActive(true);
        if (mainGameplayHUD) mainGameplayHUD.SetActive(false);
    }

    IEnumerator DelayedMissionFail()
    {
        isMissionOver = true;
        yield return new WaitForSeconds(panelDisplayDelay);
        if (missionFailPanel) missionFailPanel.SetActive(true);
        if (mainGameplayHUD) mainGameplayHUD.SetActive(false);
    }

    private void OnPlayerDeath(Vector3 pos, Vector3 force, GameObject attacker) { if (!isMissionOver) StartCoroutine(DelayedMissionFail()); }
    public void Restart() { Time.timeScale = 1f; restartloading.SetActive(true); }
    public void Home() { Time.timeScale = 1f; GoHomeloading.SetActive(true); }
    private void OnDestroy() { if (playerObject != null) EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>(playerObject, "OnDeath", OnPlayerDeath); }

    #endregion
}