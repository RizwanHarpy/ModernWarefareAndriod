/***************************************************************************\
Author:       UnityDev Faisal
\***************************************************************************/
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
//using SolarEngine;
//using SolarEngineHelper;

public class MediationManager : MonoBehaviour
{
    #region Ad_IDs
    public string rewardedVideo_Id;

    public static MediationManager Instance;

    private RewardedAd rewardedAd;
    #endregion



    int totalCoinsValue;
    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            
            DontDestroyOnLoad(this);
            print("again");
        }
        else
        {
            print("not again");

            Destroy(this.gameObject);
        }
    }
    // Start is called before the first frame update


    void Start()
    {

        

        MobileAds.SetiOSAppPauseOnBackground(true);
        MobileAds.Initialize(HandleInitCompleteAction);


    }

    private void HandleInitCompleteAction(InitializationStatus initstatus)
    {

        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {

            RequestAdmobRewarded();
            //LoadRewardedInterstitialAd();

        });
    }


    #region Request Ads
    public AdRequest CreateAdRequest()
    {
        return new AdRequest.Builder().Build();
    }
    private void RequestAdmobRewarded()
    {

        if (PlayerPrefs.GetInt("AdsRemoved") == 0)
        {
            
            if (rewardedAd != null)
            {
                rewardedAd.Destroy();
                rewardedAd = null;
            }

            Debug.Log("Loading the rewarded ad.");

            // create our request used to load the ad.
            var adRequest = new AdRequest();
            adRequest.Keywords.Add("unity-admob-sample");

            // send the request to load the ad.
            RewardedAd.Load(rewardedVideo_Id, adRequest,
                (RewardedAd ad, LoadAdError error) =>
                {
                    // if error is not null, the load request failed.
                    if (error != null || ad == null)
                    {
                        Debug.LogError("Rewarded ad failed to load an ad " +
                                       "with error : " + error);
                        RewardNotAvail = false;
                        CheckRewardAvailable();
                        return;
                    }

                    Debug.Log("Rewarded ad loaded with response : "
                              + ad.GetResponseInfo());

                    rewardedAd = ad;
                    RewardNotAvail = true;

                    //RegisterSolarEngineEventHandlers(ad, rewardedVideo_Id);
                    RegisterReloadHandler(ad);
                });

        }
        else
        {
            RewardNotAvail = false;
            CheckRewardAvailable();
        }
    }
    #endregion
    bool RewardNotAvail;
    public bool CheckRewardAvailable()
    {
        // return rewardedAd.CanShowAd();

        return RewardNotAvail;
    }


    #region Banner callback handlers

    public void HandleAdLoaded(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleAdLoaded event received");
    }

    public void HandleAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        MonoBehaviour.print("HandleFailedToReceiveAd event received with message: " + args.LoadAdError);
    }

    public void HandleAdOpened(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleAdOpened event received");
    }

    public void HandleAdClosed(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleAdClosed event received");
    }

    public void HandleAdLeftApplication(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleAdLeftApplication event received");
    }

    #endregion

    #region Interstial callback handlers 
    public void HandleOnAdLoaded(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleAdLoaded event received");
    }

    public void HandleOnAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        MonoBehaviour.print("HandleFailedToReceiveAd event received with message: "
                            + args.ToString());

    }

    public void HandleOnAdOpened(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleAdOpened event received");

    }

    public void HandleOnAdClosed(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleAdClosed event received");


    }

    public void HandleOnAdLeavingApplication(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleAdLeavingApplication event received");
    }
    #endregion
    #region AdmobRewarded_Ad callback handlers

    public void HandleRewardedAdLoaded(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleRewardedAdLoaded event received");
    }

    public void HandleRewardedAdFailedToLoad(object sender, AdErrorEventArgs args)
    {
        MonoBehaviour.print(
            "HandleRewardedAdFailedToLoad event received with message: "
                             + args.AdError.GetMessage());
        // RequestAdmobRewarded();
    }

    public void HandleRewardedAdOpening(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleRewardedAdOpening event received");
        // RequestAdmobRewarded();
    }

    public void HandleRewardedAdFailedToShow(object sender, AdErrorEventArgs args)
    {
        MonoBehaviour.print(
            "HandleRewardedAdFailedToShow event received with message: "
                             + args.AdError.GetMessage());

        //  RequestAdmobRewarded();
    }

    public void HandleRewardedAdClosed(object sender, System.EventArgs args)
    {
        MonoBehaviour.print("HandleRewardedAdClosed event received");
        RequestAdmobRewarded();

    }

    int currentCoins;
    public void HandleUserEarnedReward(object sender, Reward args) // REWARD GAIN from here
    {
        //currentCoins = PlayerPrefs.GetInt("Coins");
        //// ResourceManager.CompleteLevel(LevelManager.Instance.GameMode, LevelManager.Instance.Level.no);  // giving reward
        //// UIManager.Instance.LoadNextLevel();
        //// GamePlayPanel.Instance.OnClickSkip();
        print("You GOT REWARD!");
        //if (SkipReward == 2)
        //{
        //        //TimeMaster._ins.SaveDate();
        //        //timer = 5;
        //        //timer -= TimeMaster._ins.CheckDate();
        //        //MainMenuManager._Ins.RewardedPanel.SetActive(true);
        //        //MainMenuManager._Ins.WatchVideoReward.GetComponent<Button>().interactable = false;
        //        currentCoins += 200;
        //        PlayerPrefs.SetInt("Coins", currentCoins);
        //}
        string type = args.Type;
        double amount = args.Amount;
        //PlayerPrefs.SetInt("WatchYes", 1);
        //ShowFreeCoins();

    }

    #endregion

    #region  Ads Call Function

    public int SkipReward;
    public void ShowAdmobRewardedVideo(int Skp_Reward)
    {

        SkipReward = Skp_Reward;

        if (this.rewardedAd.CanShowAd())
        {
            this.rewardedAd.Show((Reward reward) => // Reward will go here
            {
                if (SkipReward == 0)//Get Coins
                {
                    MainMenuManager.instance.GiveCOinsRewarded();
                    //MainMenuManager.Instance.Give_Rewarded_Coins();//
                    //MainMenuManager.Instance.coinreward();
                }
                if (SkipReward == 1) // Get Cash Gameplay 
                {
                    TutorialManager.Instance.SkipTutorial();
                }
                if (SkipReward == 2) //Get ALL items
                {
                    MainMenuManager.instance.GiveGemsRewarded();
                }
                if (SkipReward == 3) //UnlockSlot
                {
                    DailyRewardManager.Instance.ClaimDay1AfterAd();
                }




            });

        }
        else
        {
            RequestAdmobRewarded();
        }

    }



    int RewardID;




    private void RegisterEventHandlers(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            RequestAdmobRewarded();
            Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
        };
    }

    private void RegisterReloadHandler(RewardedAd ad)
    {
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded Ad full screen content closed.");

            // Reload the ad so that we can show another as soon as possible.
            RequestAdmobRewarded();
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);

            // Reload the ad so that we can show another as soon as possible.
            RequestAdmobRewarded();
        };
    }

    /// <summary>
    /// //////////////////////////////////////////////////////////////////////////////
    /// </summary>
    /// <param name="ad"></param>
    /// <param name="adUnitId"></param>
    //#region SolarEngine Handlers
    //private void RegisterSolarEngineEventHandlers(RewardedAd ad, string adUnitId)
    //{
    //    ad.OnAdPaid += (AdValue adValue) =>
    //    {
    //        ImpressionAttributes i = new ImpressionAttributes { ad_platform = "AdMob", ad_id = adUnitId, ad_type = 1, ad_ecpm = adValue.Value / 1000.0, currency_type = adValue.CurrencyCode, mediation_platform = "AdMob", is_rendered = true };
    //        SolarEngine.Analytics.trackAdImpression(i);
    //    };
    //    ad.OnAdClicked += () =>
    //    {
    //        AdClickAttributes a = new AdClickAttributes { ad_platform = "AdMob", mediation_platform = "AdMob", ad_id = adUnitId, ad_type = 1 };
    //        SolarEngine.Analytics.trackAdClick(a);
    //    };
    //}
    //#endregion


}


#endregion



