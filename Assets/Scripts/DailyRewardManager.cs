using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[Serializable]
public class RewardButtonUI
{
    public Button button;
    public GameObject readyEffect;   // Active when it's time to claim
    public GameObject claimedTick;   // Active after claiming
    public GameObject lockedIcon;    // Active for future days
    public GameObject adIcon;        // NEW: Optional - drag an "Ad" icon here for Day 1
}

public class DailyRewardManager : MonoBehaviour
{
    public static DailyRewardManager Instance; // Added singleton for easier ad callback

    [Header("UI Setup")]
    public RewardButtonUI[] dayButtons = new RewardButtonUI[7];
    public Text timerText;
    public Text statusText;

    [Header("Rewards")]
    public int[] coinRewards = { 100, 200, 300, 400, 500, 600, 1000 };

    private int currentDayIndex;
    private DateTime lastClaimTime;
    private bool canClaim = false;

    void Awake() => Instance = this;

    void Start()
    {
        LoadData();
        RefreshAllButtons();
    }

    void Update()
    {
        if (!canClaim)
        {
            UpdateTimer();
        }
    }

    void LoadData()
    {
        currentDayIndex = PlayerPrefs.GetInt("DailyRewardIndex", 0);
        string lastClaimStr = PlayerPrefs.GetString("LastClaimDate", string.Empty);

        if (string.IsNullOrEmpty(lastClaimStr))
        {
            canClaim = true;
        }
        else
        {
            // Try parse to handle potential formatting errors
            if (DateTime.TryParse(lastClaimStr, out DateTime result))
                lastClaimTime = result;
            else
                canClaim = true;

            TimeSpan elapsed = DateTime.Now - lastClaimTime;
            canClaim = elapsed.TotalHours >= 24;
        }
    }

    void UpdateTimer()
    {
        TimeSpan elapsed = DateTime.Now - lastClaimTime;
        TimeSpan remaining = TimeSpan.FromHours(24) - elapsed;

        if (remaining.TotalSeconds <= 0)
        {
            canClaim = true;
            RefreshAllButtons();
            return;
        }

        if (timerText)
        {
            timerText.gameObject.SetActive(true);
            timerText.text = string.Format("{0:D2}:{1:D2}:{2:D2}",
                remaining.Hours, remaining.Minutes, remaining.Seconds);
        }
    }

    // --- BUTTON CLICK ---
    public void ClaimReward(int dayIndex)
    {
        if (!canClaim || dayIndex != currentDayIndex) return;

        // DAY 1 (Index 0) requires an Ad
        if (dayIndex == 0)
        {
            Debug.Log("Day 1 selected: Showing Rewarded Video...");
            MediationManager.Instance.ShowAdmobRewardedVideo(3);
        }
        else
        {
            // ALL OTHER DAYS: Claim immediately
            ExecuteClaim(dayIndex);
        }
    }

    // --- CALL THIS FROM YOUR AD CALLBACK ---
    // When MediationManager finishes ad (ID 3), it should call:
    // DailyRewardManager.Instance.ClaimDay1AfterAd();
    public void ClaimDay1AfterAd()
    {
        Debug.Log("Ad Finished: Granting Day 1 Reward");
        ExecuteClaim(0);
    }

    private void ExecuteClaim(int dayIndex)
    {
        // 1. Give Reward
        int reward = coinRewards[dayIndex];
        int currentCoins = PlayerPrefs.GetInt("PlayerCoins", 0);
        PlayerPrefs.SetInt("PlayerCoins", currentCoins + reward);

        // Update Main UI
        if (MainMenuManager.instance != null) MainMenuManager.instance.UpdateCurrencyUI();

        // 2. Save Time
        lastClaimTime = DateTime.Now;
        PlayerPrefs.SetString("LastClaimDate", lastClaimTime.ToString());

        // 3. Move to next day
        currentDayIndex++;
        if (currentDayIndex >= 7) currentDayIndex = 0;
        PlayerPrefs.SetInt("DailyRewardIndex", currentDayIndex);
        PlayerPrefs.Save();

        canClaim = false;
        RefreshAllButtons();

        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();
    }

    void RefreshAllButtons()
    {
        for (int i = 0; i < dayButtons.Length; i++)
        {
            dayButtons[i].readyEffect.SetActive(false);
            dayButtons[i].claimedTick.SetActive(false);
            dayButtons[i].lockedIcon.SetActive(false);
            if (dayButtons[i].adIcon) dayButtons[i].adIcon.SetActive(false);
            dayButtons[i].button.interactable = false;

            if (i < currentDayIndex)
            {
                dayButtons[i].claimedTick.SetActive(true);
            }
            else if (i == currentDayIndex)
            {
                if (canClaim)
                {
                    dayButtons[i].readyEffect.SetActive(true);
                    dayButtons[i].button.interactable = true;

                    // Show Ad icon on Day 1 button if ready
                    if (i == 0 && dayButtons[i].adIcon) dayButtons[i].adIcon.SetActive(true);

                    statusText.text = "Day " + (i + 1) + " Reward Ready!";
                    if (timerText) timerText.gameObject.SetActive(false);
                }
                else
                {
                    dayButtons[i].lockedIcon.SetActive(true);
                    statusText.text = "Next Reward in:";
                }
            }
            else
            {
                dayButtons[i].lockedIcon.SetActive(true);
            }
        }
    }
}