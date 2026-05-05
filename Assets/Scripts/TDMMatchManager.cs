using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
// --- ADD THESE OPSIVE NAMESPACES ---
using Opsive.UltimateCharacterController.Inventory;
using Opsive.Shared.Inventory;

public class TDMMinScoreManager : MonoBehaviour
{
    public static TDMMinScoreManager Instance;

    [Header("Score UI (Assign the actual Text objects)")]
    public Text blueScoreText; // The Text that shows "03"
    public Text redScoreText;  // The Text that shows "00"

    [Header("UI Panels")]
    public GameObject mainGameplayHUD;
    public GameObject pausePanel;
    public GameObject blueWinPanel;
    public GameObject redWinPanel;
    public GameObject drawPanel;
    public GameObject Weapon_Selector_Panel;


    [Header("Victory Stats UI References")]
    public Text reviveStatText;
    public Text headshotStatText;
    public Text totalKillStatText;
    public Text objectiveStatText;
    public Text totalRewardStatText;

    [Header("Coin Rewards Settings")]
    public int coinsPerHeadshot = 20;
    public int coinsPerKill = 50;
    public int coinsPerObjective = 200; // Bonus for winning
    public int coinsPerRevive = 50;



    [Header("Loading Panels")]
    public GameObject RestartLoadingPanel;
    public GameObject HomeLoadingPanel;


    [Header("Periodic Ads Settings")]
    public GameObject VipMembershippanel;
    public GameObject adWarningPanel;      // The panel that says "Ads in..."
    public Text adCountdownText;           // The text component showing 3, 2, 1
    public float adInterval = 120f;        // Show ads every 2 minutes
    private float currentAdTimer = 0f;
    private bool isShowingAdSequence = false;


    [Header("Gun Selection (In-Game)")]
    public List<WeaponSelector> weaponButtons = new List<WeaponSelector>();
    public GameObject[] lockIcons;


    [Header("Headshot System")]
    public GameObject headshotUIObject;
    public float headshotDisplayTime = 1.5f;

    [Header("Match Settings")]
    public float matchDuration = 180f;
    public Text timerText;

    private float m_TimeRemaining;
    private bool m_MatchEnded = false;
    private bool isPaused = false;

    // Trackers for the Victory Screen
    private int sessionHeadshots = 0;
    private int sessionKills = 0;
    private int sessionRevives = 0;
    private Coroutine headshotCoroutine;

    // Tracker for the player currently in the scene
    private GameObject m_CurrentPlayerInstance;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        m_TimeRemaining = matchDuration;
        Time.timeScale = 1;

        if (redWinPanel) redWinPanel.SetActive(false);
        if (blueWinPanel) blueWinPanel.SetActive(false);
        if (drawPanel) drawPanel.SetActive(false);

        // --- NEW: Register for Respawn Events ---
        if (NewPrefabRespawner.Instance != null)
        {
            NewPrefabRespawner.Instance.OnRespawnEvent.AddListener(HandlePlayerRespawned);
            // Manually handle the initial player if one exists
            if (NewPrefabRespawner.Instance.initialPlayer != null)
                HandlePlayerRespawned(NewPrefabRespawner.Instance.initialPlayer);
        }
        UpdateTimerUI();
        StartCoroutine(EquipStartingGunDelayed());
    }

    private void Update()
    {
        //if (m_MatchEnded) return;

        if (m_MatchEnded || isPaused || isShowingAdSequence) return;

        // --- Ad Timer Logic ---
        currentAdTimer += Time.deltaTime;
        if (currentAdTimer >= adInterval)
        {
            StartCoroutine(AdCountdownSequence());
        }
        if (m_TimeRemaining > 0)
        {
            m_TimeRemaining -= Time.deltaTime;
            if (m_TimeRemaining <= 0)
            {
                m_TimeRemaining = 0;
                UpdateTimerUI();
                EndMatch();
            }
            else
            {
                UpdateTimerUI();
            }
        }
    }
    public void BuyInappProducts(string productname)
    {
        Time.timeScale = 1f;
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
        if (vip == "1" && isboughtvip != 1)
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
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    // --- NEW: Function to track the player and refill ammo on spawn ---
    private void HandlePlayerRespawned(GameObject newPlayer)
    {
        m_CurrentPlayerInstance = newPlayer;
        StartCoroutine(RefillAmmoDelayed(newPlayer));
    }

    IEnumerator RefillAmmoDelayed(GameObject player)
    {
        // Wait a small moment for Opsive to initialize the new items
        yield return new WaitForSeconds(0.1f);
        RefillPlayerAmmo(player);
    }

    public void RefillPlayerAmmo(GameObject player)
    {
        if (player == null) return;

        var inventory = player.GetComponent<Opsive.UltimateCharacterController.Inventory.Inventory>();
        if (inventory == null) return;

        int targetAmount = 100;
        var itemIdentifiers = inventory.GetAllItemIdentifiers();

        foreach (var itemIdentifier in itemIdentifiers)
        {
            if (itemIdentifier == null) continue;
            int currentAmount = inventory.GetItemIdentifierAmount(itemIdentifier);

            // Amount 1 is usually the Gun itself. We only want to refill ammo (Amount != 1)
            if (currentAmount < targetAmount && currentAmount != 1)
            {
                int amountToAdd = targetAmount - currentAmount;
                inventory.Pickup(itemIdentifier, amountToAdd, -1, true, true);
            }
        }
        Debug.Log("<color=yellow>[TDM Ammo]</color> Refilled to 100 for " + player.name);
    }
    // Call this whenever a kill is confirmed to track for rewards
    public void AddKill()
    {
        sessionKills++;
    }


    #region Pause & Gun Selection Logic
    public void PauseGame()
    {
        if (m_MatchEnded) return;
        isPaused = true;
        Time.timeScale = 0;
        if (pausePanel) pausePanel.SetActive(true);
        if (mainGameplayHUD) mainGameplayHUD.SetActive(false);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1;
        if (pausePanel) pausePanel.SetActive(false);
        if (mainGameplayHUD) mainGameplayHUD.SetActive(true);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
        if (show_ads.instance != null) show_ads.instance.ShowGame_Inter();
    }

    public void OPenWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(true);
        mainGameplayHUD.SetActive(false);

        // --- FIX 1: Refresh the buttons EVERY TIME the panel opens ---
        UpdateGunButtonsUI();

        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    public void ClosedWeaponSelector()
    {
        Weapon_Selector_Panel.SetActive(false);
        mainGameplayHUD.SetActive(true);
        Time.timeScale = 1f;

        RefillPlayerAmmo(m_CurrentPlayerInstance);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    IEnumerator EquipStartingGunDelayed()
    {
        yield return new WaitForEndOfFrame();
        int savedGun = PlayerPrefs.GetInt("SelectedGunIndex", 0);
        if (savedGun < weaponButtons.Count) weaponButtons[savedGun].EquipThisWeapon(true);

        // Update UI after equipping
        UpdateGunButtonsUI();
    }

    public void UpdateGunButtonsUI()
    {
        // --- FIX 2: Solid logic for Locks and Interactivity ---
        int selectedIndex = PlayerPrefs.GetInt("SelectedGunIndex", 0);

        for (int i = 0; i < weaponButtons.Count; i++)
        {
            // 1. Ownership Check: Index 0 is ALWAYS free, others check PlayerPrefs
            bool isOwned = (i == 0) || (PlayerPrefs.GetInt("GunOwned_" + i, 0) == 1);

            // 2. Set Button Interactivity
            Button btn = weaponButtons[i].GetComponent<Button>();
            if (btn != null)
            {
                btn.interactable = isOwned;
            }

            // 3. Show/Hide Lock Icons
            if (lockIcons != null && i < lockIcons.Length)
            {
                if (lockIcons[i] != null)
                {
                    // If owned, lock icon is FALSE (inactive). If not owned, lock icon is TRUE (active).
                    lockIcons[i].SetActive(!isOwned);
                }
            }

            // 4. Update Selection Highlighter
            if (weaponButtons[i].selectionHighlighter != null)
            {
                weaponButtons[i].selectionHighlighter.SetActive(i == selectedIndex);
            }
        }
    }
    #endregion




    private void EndMatch()
    {
        if (m_MatchEnded) return;
        m_MatchEnded = true;

        // --- NEW LOGIC: READ NUMBERS FROM THE UI TEXT ---
        int blueScore = 0;
        int redScore = 0;

        if (blueScoreText != null)
            int.TryParse(blueScoreText.text, out blueScore);

        if (redScoreText != null)
            int.TryParse(redScoreText.text, out redScore);


        // --- NEW REWARD CALCULATION LOGIC ---
        int hsTotal = sessionHeadshots * coinsPerHeadshot;
        int killTotal = sessionKills * coinsPerKill;
        int reviveTotal = sessionRevives * coinsPerRevive;
        // Objective bonus awarded if player team (blue) wins
        int objTotal = (blueScore > redScore) ? coinsPerObjective : 0;
        int grandTotal = hsTotal + killTotal + reviveTotal + objTotal;

        // Update Victory UI Texts
        if (headshotStatText) headshotStatText.text = hsTotal.ToString();
        if (totalKillStatText) totalKillStatText.text = killTotal.ToString();
        if (reviveStatText) reviveStatText.text = reviveTotal.ToString();
        if (objectiveStatText) objectiveStatText.text = objTotal.ToString();
        if (totalRewardStatText) totalRewardStatText.text = grandTotal.ToString();

        // Save Coins
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + grandTotal);
        PlayerPrefs.Save();
        // ------------------------------------


        // DEBUG: This will now show exactly what you see on the screen
        Debug.Log("<color=yellow>FINAL SCORE READ FROM UI</color> -> Blue: " + blueScore + " | Red: " + redScore);

        if (blueWinPanel) blueWinPanel.SetActive(false);
        if (redWinPanel) redWinPanel.SetActive(false);
        if (drawPanel) drawPanel.SetActive(false);

        if (blueScore > redScore)
        {
            Debug.Log("Result: BLUE WINS");
            if (blueWinPanel) blueWinPanel.SetActive(true);
        }
        else if (redScore > blueScore)
        {
            Debug.Log("Result: RED WINS");
            if (redWinPanel) redWinPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Result: DRAW");
            if (drawPanel) drawPanel.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            float timeToDisplay = Mathf.Max(0, m_TimeRemaining);
            int minutes = Mathf.FloorToInt(timeToDisplay / 60);
            int seconds = Mathf.FloorToInt(timeToDisplay % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void TriggerHeadshotUI()
    {
        sessionHeadshots++; // Track headshot for rewards
        if (headshotUIObject == null) return;
        StopAllCoroutines();
        StartCoroutine(ShowHeadshotRoutine());
    }

    private IEnumerator ShowHeadshotRoutine()
    {
        headshotUIObject.SetActive(true);
        yield return new WaitForSeconds(headshotDisplayTime);
        headshotUIObject.SetActive(false);
    }

    public void RestartTDM()
    {
        Time.timeScale = 1; RestartLoadingPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void GoHomeTDm() 
    {
        Time.timeScale = 1; HomeLoadingPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
}