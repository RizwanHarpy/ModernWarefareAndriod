using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class GameModeData
{
    public string modeName;
    public string sceneName;
    public string modeID;
}

[System.Serializable]
public class LevelButtonObjects
{
    public Button button;
    public GameObject openUI;
    public GameObject lockedUI;
    public GameObject playedUI;
    [Header("Mission Info")]
    public string missionName;       
    public string missionDetails;
}

[System.Serializable]
public class GunData
{
    public string gunName;
    public int coinPrice;
    public int gemPrice;
    public GameObject menuVisual;
    public bool isFree;
}

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager instance;

    public GameObject vip1;
    public GameObject vip0;

    [Header("Buttons To Interactables")]
    public Button Removeadsbuttonmainmenu;
    public Button unlockallgunsgunselection;

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject mainMenuPanelVfx;
    public GameObject modeSelectionPanel;
    public GameObject levelSelectionPanel;
    public GameObject GunSelectionpanel;
    public GameObject GunSelectionpanelvfx;
    public GameObject DailyRewardpanel;
    public GameObject loadingPanel;
    public GameObject loadingPanelTDM;
    public GameObject loadingPanelOpenFreeMode;

    public GameObject RemoveadsPanel;
    public GameObject unlockAllGunsPanel;
    public GameObject ShopPanel;


    public GameObject RemoveadsPanelpopup;
    public GameObject unlockAllGunsPanelpopup;
    public GameObject vipmembershipPanelpopup;


    [Header("Mode Selection Ticks & Tabs")]
    public GameObject[] modeTicks;          // Icons that show which mode is selected
    public GameObject simpleModesPanel;     // Container for Simple Level buttons
    public GameObject tdmModesPanel;        // Container for TDM buttons
    public GameObject simpleBtnSelector;    // Highlight for Simple Mode Tab
    public GameObject tdmBtnSelector;       // Highlight for TDM Mode Tab

    [Header("Level Info UI Display")]
    public Text missionTitleText;           // The UI Text for Mission Title
    public Text missionDetailText;          // The UI Text for Mission Description

    [Header("Player Name System")]
    public GameObject nameDisplayBar;
    public Text nameDisplayText;
    public InputField nameInputField;
    public Button saveNameBtn;

    [Header("Currency UI Arrays")]
    public Text[] coinDisplayTexts;
    public Text[] gemDisplayTexts;

    [Header("Mode Configuration")]
    public List<GameModeData> modes = new List<GameModeData>();

    [Header("Level Buttons")]
    public LevelButtonObjects[] levelButtons;

    private GameModeData selectedMode;

    [Header("Gun Selection System")]
    public Text currentGunNameText; // <--- Assign your Gun Name UI Text here
    public List<GunData> gunList = new List<GunData>();
    public GameObject[] gunSpecsUI;
    public GameObject[] gunSelectors;
    public Button nextBtn, prevBtn;
    public Button buyBtn, selectBtn;
    public Text priceText;

    private int currentViewingGunIndex = 0;

    private void OnEnable()
    {
        instance = this;
    }
    private void Update()
    {
        if (PlayerPrefs.GetInt("removeads") == 1)
        {
            Removeadsbuttonmainmenu.interactable = false;
        }
        if (PlayerPrefs.GetInt("Gununlocked") == 1)
        {
            unlockallgunsgunselection.interactable = false;
        }
    }

    private void Start()
    {
        // 1. Basic Setup
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
        if (mainMenuPanelVfx) mainMenuPanelVfx.SetActive(true);
        if (modeSelectionPanel) modeSelectionPanel.SetActive(false);
        if (levelSelectionPanel) levelSelectionPanel.SetActive(false);
        if (GunSelectionpanel) GunSelectionpanel.SetActive(false);
        if (GunSelectionpanelvfx) GunSelectionpanelvfx.SetActive(false);
        if (RemoveadsPanel) RemoveadsPanel.SetActive(false);
        if (unlockAllGunsPanel) unlockAllGunsPanel.SetActive(false);
        if (ShopPanel) ShopPanel.SetActive(false);
        Time.timeScale = 1;

        //string vip = PlayerPrefs.GetString("Show_subpanelingame", "0");



        //if (vip == "1")
        //{
        //    vip1.SetActive(true);
        //}
        //else
        //{
        //    vip0.SetActive(true);
        //}


        // 2. Setup Mode Tabs
        ShowSimpleModes();

        // 3. Setup Name System
        string savedName = PlayerPrefs.GetString("PlayerName", "Player");
        if (nameInputField != null)
        {
            nameInputField.text = savedName;
            if (nameInputField.placeholder != null)
            {
                Text placeholderText = nameInputField.placeholder.GetComponent<Text>();
                if (placeholderText != null) placeholderText.text = savedName;
            }
        }

        if (nameDisplayBar) nameDisplayBar.SetActive(false);
        if (saveNameBtn)
        {
            saveNameBtn.onClick.RemoveAllListeners();
            saveNameBtn.onClick.AddListener(SaveName);
        }
        TriggerNameSequence();

        // 4. Gun Ownership & Currency
        if (gunList.Count > 0 && gunList[0].isFree) PlayerPrefs.SetInt("GunOwned_0", 1);
        //if (!PlayerPrefs.HasKey("PlayerCoins")) PlayerPrefs.SetInt("PlayerCoins", 100);
        if (!PlayerPrefs.HasKey("PlayerCoins") || PlayerPrefs.GetInt("PlayerCoins") == 0)
        {
            PlayerPrefs.SetInt("PlayerCoins", 100);
            PlayerPrefs.Save(); // Force save to disk
        }
        if (!PlayerPrefs.HasKey("PlayerGems")) PlayerPrefs.SetInt("PlayerGems", 100);

        UpdateCurrencyUI();

        // 5. Load Gun Selection
        currentViewingGunIndex = PlayerPrefs.GetInt("SelectedGunIndex", 0);
        UpdateGunSelectionUI();
    }

    public void BuyInappProducts(string productname)
    {
        InApp_Manager.instance_.Buy_Products(productname);
        if(AudioManager.Instance!= null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void RestorePurchase()
    {
        InApp_Manager.instance_.RestorePurchases();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void RewardedVideoMainMenu()
    {
        MediationManager.Instance.ShowAdmobRewardedVideo(0);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void RewardedVideoGemsMainMenu()
    {
        MediationManager.Instance.ShowAdmobRewardedVideo(2);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void GiveCOinsRewarded()
    {
        // 1. FETCH current coins and ADD 750
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + 500);
        PlayerPrefs.Save();
        UpdateCurrencyUI();
    }
    public void GiveCOinsinapp(int amount)
    {
        // 1. FETCH current coins and ADD 750
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + amount);
        PlayerPrefs.Save();
        UpdateCurrencyUI();
    }
    public void GiveGemsinapp(int amount)
    {
        // 1. FETCH current coins and ADD 750
        int currentGems = PlayerPrefs.GetInt("PlayerGems", 0);
        PlayerPrefs.SetInt("PlayerGems", currentGems + amount);
        PlayerPrefs.Save();
        UpdateCurrencyUI();
    }
    public void GiveGemsRewarded()
    {
        // 1. FETCH current coins and ADD 750
        int currentGems = PlayerPrefs.GetInt("PlayerGems", 0);
        PlayerPrefs.SetInt("PlayerGems", currentGems + 50);
        PlayerPrefs.Save();
        UpdateCurrencyUI();
    }
    #region Tab & Tick Logic

    public void OpenShopPanel()
    {
        ShopPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
        mainMenuPanelVfx.SetActive(false);
        GunSelectionpanelvfx.SetActive(false);
        modeSelectionPanel.SetActive(false);
        levelSelectionPanel.SetActive(false);
        GunSelectionpanel.SetActive(false);
        RemoveadsPanel.SetActive(false);
        unlockAllGunsPanel.SetActive(false);
        DailyRewardpanel.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void openremoveadspanel()
    {
        mainMenuPanel.SetActive(false);
        RemoveadsPanel.SetActive(true);
        mainMenuPanelVfx.SetActive(false);
        GunSelectionpanelvfx.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void openunlockallgun()
    {
        mainMenuPanel.SetActive(false);
        GunSelectionpanel.SetActive(false);
        unlockAllGunsPanel.SetActive(true);
        mainMenuPanelVfx.SetActive(false);
        GunSelectionpanelvfx.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void closeunlockallguns()
    {
        mainMenuPanel.SetActive(false);
        GunSelectionpanel.SetActive(true);
        unlockAllGunsPanel.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void ShowSimpleModes()
    {
        if (simpleModesPanel) simpleModesPanel.SetActive(true);
        if (tdmModesPanel) tdmModesPanel.SetActive(false);
        if (simpleBtnSelector) simpleBtnSelector.SetActive(true);
        if (tdmBtnSelector) tdmBtnSelector.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void ShowTDMModes()
    {
        if (simpleModesPanel) simpleModesPanel.SetActive(false);
        if (tdmModesPanel) tdmModesPanel.SetActive(true);
        if (simpleBtnSelector) simpleBtnSelector.SetActive(false);
        if (tdmBtnSelector) tdmBtnSelector.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void SelectMode(int modeIndex)
    {
        if (modeIndex >= modes.Count) return;
        selectedMode = modes[modeIndex];

        PlayerPrefs.SetString("ActiveModeID", selectedMode.modeID);
        PlayerPrefs.SetString("NextSceneToLoad", selectedMode.sceneName);

        // Update Ticks
        for (int i = 0; i < modeTicks.Length; i++)
        {
            if (modeTicks[i] != null) modeTicks[i].SetActive(i == modeIndex);
        }

        levelSelectionPanel.SetActive(true);
        UpdateLevelButtonsUI();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    #endregion

    #region Mission Info & Levels
    public void UpdateLevelButtonsUI()
    {
        if (selectedMode == null) return;
        string progressKey = selectedMode.modeID + "_SavedLevelIndex";
        int reachedLevel = PlayerPrefs.GetInt(progressKey, 0);

        // Show details of the currently unlocked level by default
        int initialDisplay = Mathf.Clamp(reachedLevel, 0, levelButtons.Length - 1);
        ShowMissionDetails(initialDisplay);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i;
            levelButtons[i].lockedUI.SetActive(false);
            levelButtons[i].openUI.SetActive(false);
            levelButtons[i].playedUI.SetActive(false);
            levelButtons[i].button.onClick.RemoveAllListeners();

            if (i < reachedLevel)
            {
                levelButtons[i].playedUI.SetActive(true);
                levelButtons[i].button.interactable = true;
                levelButtons[i].button.onClick.AddListener(() => {
                    ShowMissionDetails(levelIndex);
                    StartGame(levelIndex);
                });
            }
            else if (i == reachedLevel)
            {
                levelButtons[i].openUI.SetActive(true);
                levelButtons[i].button.interactable = true;
                levelButtons[i].button.onClick.AddListener(() => {
                    ShowMissionDetails(levelIndex);
                    StartGame(levelIndex);
                });
            }
            else
            {
                levelButtons[i].lockedUI.SetActive(true);
                levelButtons[i].button.interactable = false;
            }
        }
    }

    public void ShowMissionDetails(int index)
    {
        if (index >= 0 && index < levelButtons.Length)
        {
            if (missionTitleText) missionTitleText.text = levelButtons[index].missionName;
            if (missionDetailText) missionDetailText.text = levelButtons[index].missionDetails;
        }
    }

    void StartGame(int index)
    {
        PlayerPrefs.SetInt(selectedMode.modeID + "_SelectedLevel", index);
        PlayerPrefs.Save();
        loadingPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    #endregion

    #region Gun Selection System

    // --- NEW: UNLOCK ALL GUNS ---
    public void UnlockAllGuns()
    {
        Debug.Log("<color=yellow>[Cheat]</color> Unlocking all guns...");

        for (int i = 0; i < gunList.Count; i++)
        {
            // Set every gun index to owned
            PlayerPrefs.SetInt("GunOwned_" + i, 1);
            PlayerPrefs.SetInt("Gununlocked", 1);
        }

        PlayerPrefs.Save(); // Save to disk

        // Refresh the UI so the Buy buttons turn into Select buttons immediately
        UpdateGunSelectionUI();

        //if (AudioManager.Instance != null)
        //{
        //    AudioManager.Instance.PlayButtonClick();
        //}
    }


    public void JumpToGun(int index)
    {
        if (index < 0 || index >= gunList.Count) return;
        currentViewingGunIndex = index;
        UpdateGunSelectionUI();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void ChangeGun(int direction)
    {
        if (gunList.Count == 0) return;
        currentViewingGunIndex += direction;
        if (currentViewingGunIndex < 0) currentViewingGunIndex = gunList.Count - 1;
        if (currentViewingGunIndex >= gunList.Count) currentViewingGunIndex = 0;
        UpdateGunSelectionUI();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void UpdateGunSelectionUI()
    {

        if (gunList.Count == 0) return;
        int equippedIndex = PlayerPrefs.GetInt("SelectedGunIndex", 0);
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins");
        int currentGems = PlayerPrefs.GetInt("PlayerGems");

        // --- UPDATE GUN NAME ---
        if (currentGunNameText != null)
            currentGunNameText.text = gunList[currentViewingGunIndex].gunName;

        for (int i = 0; i < gunList.Count; i++)
        {
            if (gunList[i].menuVisual != null) gunList[i].menuVisual.SetActive(i == currentViewingGunIndex);
            if (i < gunSpecsUI.Length && gunSpecsUI[i] != null) gunSpecsUI[i].SetActive(i == currentViewingGunIndex);
            if (i < gunSelectors.Length && gunSelectors[i] != null) gunSelectors[i].SetActive(i == currentViewingGunIndex);
        }

        bool isOwned = gunList[currentViewingGunIndex].isFree || PlayerPrefs.GetInt("GunOwned_" + currentViewingGunIndex, 0) == 1;

        if (isOwned)
        {
            if (priceText) priceText.text = "OWNED";
            if (buyBtn) buyBtn.gameObject.SetActive(false);
            if (selectBtn)
            {
                selectBtn.gameObject.SetActive(true);
                selectBtn.interactable = true;
                bool isCurrentlyEquipped = (currentViewingGunIndex == equippedIndex);
                Text btnTxt = selectBtn.GetComponentInChildren<Text>();
                if (btnTxt) btnTxt.text = isCurrentlyEquipped ? "EQUIPPED" : "SELECT";
            }
        }
        else
        {
            if (gunList[currentViewingGunIndex].gemPrice > 0)
                priceText.text = gunList[currentViewingGunIndex].gemPrice + " GEMS";
            else
                priceText.text = "$" + gunList[currentViewingGunIndex].coinPrice;

            if (buyBtn)
            {
                buyBtn.gameObject.SetActive(true);
                bool canAfford = (gunList[currentViewingGunIndex].gemPrice > 0) ?
                    (currentGems >= gunList[currentViewingGunIndex].gemPrice) :
                    (currentCoins >= gunList[currentViewingGunIndex].coinPrice);
                buyBtn.interactable = canAfford;
            }
            if (selectBtn) selectBtn.gameObject.SetActive(false);
        }
    }

    public void BuyGun()
    {
        GunData currentGun = gunList[currentViewingGunIndex];
        bool success = (currentGun.gemPrice > 0) ? SpendCurrency(currentGun.gemPrice, true) : SpendCurrency(currentGun.coinPrice, false);
        if (success)
        {
            PlayerPrefs.SetInt("GunOwned_" + currentViewingGunIndex, 1);
            PlayerPrefs.Save();
            UpdateGunSelectionUI();
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void SelectGun()
    {
        PlayerPrefs.SetInt("SelectedGunIndex", currentViewingGunIndex);
        PlayerPrefs.Save();
        UpdateGunSelectionUI();
        GunSelectionpanel.SetActive(false);
        GunSelectionpanelvfx.SetActive(false);
        modeSelectionPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    #endregion

    #region Currency & Name Logic
    public void UpdateCurrencyUI()
    {
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins");
        int currentGems = PlayerPrefs.GetInt("PlayerGems");
        foreach (Text t in coinDisplayTexts) if (t != null) t.text = currentCoins.ToString();
        foreach (Text t in gemDisplayTexts) if (t != null) t.text = currentGems.ToString();
    }

    public void AddCurrency(int amount, bool isGem)
    {
        string key = isGem ? "PlayerGems" : "PlayerCoins";
        PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key) + amount);
        PlayerPrefs.Save();
        UpdateCurrencyUI();
    }

    public bool SpendCurrency(int amount, bool isGem)
    {
        string key = isGem ? "PlayerGems" : "PlayerCoins";
        int current = PlayerPrefs.GetInt(key);
        if (current >= amount)
        {
            PlayerPrefs.SetInt(key, current - amount);
            PlayerPrefs.Save();
            UpdateCurrencyUI();
            return true;
        }
        return false;
    }

    public void SaveName()
    {
        if (nameInputField != null && !string.IsNullOrEmpty(nameInputField.text))
        {
            PlayerPrefs.SetString("PlayerName", nameInputField.text);
            PlayerPrefs.Save();
            if (nameDisplayText != null) nameDisplayText.text = "Welcome, " + nameInputField.text;
            TriggerNameSequence();
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void TriggerNameSequence()
    {
        if (nameDisplayBar == null) return;
        StopCoroutine("ShowNameRoutine");
        StartCoroutine("ShowNameRoutine");
    }

    private IEnumerator ShowNameRoutine()
    {
        nameDisplayBar.SetActive(false);
        yield return new WaitForSeconds(1f);
        string savedName = PlayerPrefs.GetString("PlayerName", "Player");
        if (nameDisplayText != null) nameDisplayText.text = "Welcome, " + savedName;
        nameDisplayBar.SetActive(true);
        yield return new WaitForSeconds(1f);
        nameDisplayBar.SetActive(false);
    }
    #endregion

    #region Navigation
    public void OpenModeSelection()
    {
        string showremoveads = PlayerPrefs.GetString("removeads_panelon", "0");
        int adsremoved = PlayerPrefs.GetInt("removeads", 0);
        
        if(showremoveads == "1" && adsremoved != 1)
        {
            //GunSelectionpanel.SetActive(false);
            mainMenuPanelVfx.SetActive(false);
            RemoveadsPanelpopup.SetActive(true);
        }
        else
        {
            mainMenuPanel.SetActive(false);
            mainMenuPanelVfx.SetActive(false);
            modeSelectionPanel.SetActive(true);
        }
           
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void closeremoveadspopup()
    {
        mainMenuPanel.SetActive(false);
        GunSelectionpanel.SetActive(false);
        RemoveadsPanelpopup.SetActive(false);
        modeSelectionPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void OpenGunSelection()
    {
        string showvip = PlayerPrefs.GetString("Show_subpanelingame", "0");
        int isboughtvip = PlayerPrefs.GetInt("vipmemebershipboughts", 0);

        if (showvip == "1" && isboughtvip!= 1)
        {
            //mainMenuPanel.SetActive(false);
            vipmembershipPanelpopup.SetActive(true);
            mainMenuPanelVfx.SetActive(false);

        }
        else
        {
            mainMenuPanel.SetActive(false);
            mainMenuPanelVfx.SetActive(false);
            GunSelectionpanel.SetActive(true);
            GunSelectionpanelvfx.SetActive(true);
        }

        UpdateGunSelectionUI();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void closevipmembershippopup()
    {
        mainMenuPanel.SetActive(false);
        vipmembershipPanelpopup.SetActive(false);
        GunSelectionpanel.SetActive(true);
        GunSelectionpanelvfx.SetActive(true);
        UpdateGunSelectionUI();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void CloseGunSelection()
    {
        BackToMain();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        if(show_ads.instance!= null)
        {
            show_ads.instance.ShowMain_Inter();
        }
    }
        //=> BackToMain();
    public void OpenDailyReward()
    {
        mainMenuPanel.SetActive(false);
        mainMenuPanelVfx.SetActive(false);
        DailyRewardpanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void CloseDaiylReward()
    {
        string showunlockallgun = PlayerPrefs.GetString("Show_unlock_panelingame", "0");
        int isunlockall = PlayerPrefs.GetInt("unlockallbought", 0);

        if (showunlockallgun == "1" && isunlockall != 1)
        {
            unlockAllGunsPanelpopup.SetActive(true);
            DailyRewardpanel.SetActive(false);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayButtonClick();
            }
        }
        else
        {
            BackToMain();
        }
    }

    public void closeunlockallgunsspopup()
    {
        unlockAllGunsPanelpopup.SetActive(false);
        BackToMain();
    }
    public void PlayTDMMatch()
    {
        mainMenuPanel.SetActive(false);
        mainMenuPanelVfx.SetActive(false);
        loadingPanelTDM.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }

    }
    public void PlayOpenFreeMode()
    {
        loadingPanelOpenFreeMode.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }


    public void BackToMain()
    {
        mainMenuPanel.SetActive(true);
        mainMenuPanelVfx.SetActive(true);
        modeSelectionPanel.SetActive(false);
        levelSelectionPanel.SetActive(false);
        GunSelectionpanel.SetActive(false);
        GunSelectionpanelvfx.SetActive(false);
        RemoveadsPanel.SetActive(false);
        unlockAllGunsPanel.SetActive(false);
        ShopPanel.SetActive(false);
        DailyRewardpanel.SetActive(false);
        TriggerNameSequence();
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        if (show_ads.instance != null)
        {
            show_ads.instance.ShowMain_Inter();
        }
    }

    public void BackToModes()
    { 
        modeSelectionPanel.SetActive(true); levelSelectionPanel.SetActive(false);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        if (show_ads.instance != null)
        {
            show_ads.instance.ShowMain_Inter();
        }

    }
    #endregion
}