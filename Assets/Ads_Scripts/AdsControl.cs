using GoogleMobileAds;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
//using SolarEngine;               // Solar Engine 01
//using SolarEngineHelper;        // Solar Engine 02
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdsControl : MonoBehaviour
{
    [Header("Settings")]
    public bool isTestAds;

    public static AdsControl _ins;

    private bool adsRemoved = false;
    public bool AdsRemoved => adsRemoved;

    public string Admob_AppID_Android;
    public string Admob_AppID_IOS;
    private string admobAppid;

    [Header("App Open Ad Unit IDs")]
    public string appOpenAdUnitIdAndroid = "ca-app-pub-3940256099942544/9257395921";
    public string appOpenAdUnitIdIOS = "ca-app-pub-3940256099942544/5575463023";

    [Header("Ad Unit IDs (Set in Inspector)")]
    [Tooltip("Interstitial Ad Unit ID #1")]
    public string interstitialAdUnitId1 = "ca-app-pub-3940256099942544/1033173712";

    //[Tooltip("Interstitial Ad Unit ID #2")]
    //public string interstitialAdUnitId2 = "ca-app-pub-3940256099942544/1033173712";

    [Tooltip("Interstitial Ad Unit ID #3")]
    public string interstitialAdUnitId3 = "ca-app-pub-3940256099942544/1033173712";

    //[Tooltip("Interstitial Ad Unit ID #4")]
    //public string interstitialAdUnitId4 = "ca-app-pub-3940256099942544/1033173712";

    [Space(10)]
    [Tooltip("Banner Top Ad Unit ID")]
    public string bannerAdUnitIdTop = "ca-app-pub-3940256099942544/6300978111";

    [Tooltip("Banner Big (Medium Rectangle) Ad Unit ID")]
    public string bannerAdUnitIdBig = "ca-app-pub-3940256099942544/6300978111";




    BannerView bannerViewTop;
    BannerView bannerViewBig;
    InterstitialAd Inters_ads_01;
    //InterstitialAd Inters_ads_02;
    InterstitialAd Inters_ads_03;
    //InterstitialAd Inters_ads_04;

    // App Open Ad
    private AppOpenAd appOpenAd;
    private bool isShowingAppOpenAd = false;
    private string currentAppOpenAdUnitId;

    private bool isFirstLaunch = true;

    private void Awake()
    {
        //SolarEngine.Analytics.preInitSeSdk("b43571822dc27d2e");
        _ins = this;

        ////Always Above From InitAdmobapp()
        //InitSolarEngine();

        ///  // Solar Engine 03    

        if (PlayerPrefs.GetInt("removeads") != 1)
        {
            InitAdmobApp();
        }
        else if (PlayerPrefs.GetInt("removeads") == 1)
        {
            if (adsRemoved) return;

            adsRemoved = true;
        }
    }

    private void Start()
    {
        

        if (PlayerPrefs.GetInt("removeads") != 1)
        {
            RequestBannerTop();
            RequestBannerBig();
            Request_Inter_01();
            //Request_Inter_02();
            Request_Inter_03();
            //Request_Inter_04();

            HideAdBannerBig();
            HideAdBannerTop();
        }
    }


    #region Remove Ads

    //public void RemoveAllAds()
    //{
    //    print("Ads Remove Process 1");

    //    //PlayerPrefs.SetInt("AdsRemoved", 1);
    //    //PlayerPrefs.Save();

    //    Debug.Log("*** ALL ADS REMOVED ***");

    //    DestroyAdBannerBig();
    //    DestroyAdBannerTop();
    //    DestroyInter_01_Ad();
    //    DestroyInter_02_Ad();
    //    DestroyInter_03_Ad();
    //    DestroyInter_04_Ad();
    //}

    #endregion



    //    public void InitAdmobApp()
    //    {

    //#if UNITY_ANDROID
    //        admobAppid = Admob_AppID_Android;
    //#elif UNITY_IOS
    //        admobAppid = Admob_AppID_IOS;
    //#endif

    //            MobileAds.Initialize(HandleInitCompleteAction);
    //            LoadAppOpenAd();
    //        //  this.RequestBanner();
    //        //Advertisement.Initialize("3726907");

    //    }

    public void InitAdmobApp()
    {
#if UNITY_ANDROID
        admobAppid = Admob_AppID_Android;
#elif UNITY_IOS
    admobAppid = Admob_AppID_IOS;
#endif

        Debug.Log("Initializing AdMob...");

        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            Debug.Log("AdMob Initialized ✅");

            // ✅ LOAD APP OPEN AFTER INIT
            LoadAppOpenAd();
        });
    }

    private void HandleInitCompleteAction(InitializationStatus initstatus)
    // the main thread.
    // In this example we use MobileAdsEventExecutor to schedule these calls on
    {
        Debug.Log("Initialization complete.");

        // Callbacks from GoogleMobileAds are not guaranteed to be called on
        // the next Update() loop.

    }
    //private void InitSolarEngine()
    //{
    //    SEConfig seConfig = new SEConfig();
    //    seConfig.logEnabled = true;

    //    // SAFE GDPR CHECK:
    //    // We use a safe default because ConsentInformation might not be ready yet.
    //    // You can update this later using Analytics.setGDPRArea() if the consent status changes.

    //    // If we strictly know it's required, we set it. Otherwise, default to false (or true to be safer).
    //    bool isGdpr = ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

    //    seConfig.isGDPRArea = isGdpr;
    //    seConfig.isDebugModel = isTestAds; // Useful to see logs in Test Mode

    //    // Initialize SE independent of AdMob
    //    SolarEngine.Analytics.initSeSdk("b43571822dc27d2e", seConfig);

    //    if (isGdpr)
    //    {
    //        SolarEngine.Analytics.setGDPRArea(true);
    //        Debug.Log("SolarEngine: Configured for GDPR");
    //    }
    //    else
    //    {
    //        Debug.Log("SolarEngine: Configured for Non-GDPR");
    //    }
    //}


    // Solar Engine 04
    // That is the whole Solar Engine Funationlaity we have to add First in the Ads Control . That controls the Interstitial , Banner and the Rewarded.
    //#region SolarEngine Handlers     

    //private void RegisterInterstitialAdEventHandlers(InterstitialAd ad, string adUnitId, int adType)
    //{
    //    ad.OnAdPaid += (AdValue adValue) =>
    //    {
    //        ImpressionAttributes impressionAttributes = new ImpressionAttributes
    //        {
    //            ad_platform = "AdMob",
    //            ad_id = adUnitId,
    //            ad_type = adType,
    //            ad_ecpm = adValue.Value / 1000.0,
    //            currency_type = adValue.CurrencyCode,
    //            mediation_platform = "AdMob",
    //            is_rendered = true
    //        };
    //        SolarEngine.Analytics.trackAdImpression(impressionAttributes);
    //    };
    //    ad.OnAdClicked += () =>
    //    {
    //        AdClickAttributes adClickAttributes = new AdClickAttributes
    //        {
    //            ad_platform = "AdMob",
    //            mediation_platform = "AdMob",
    //            ad_id = adUnitId,
    //            ad_type = adType
    //        };
    //        SolarEngine.Analytics.trackAdClick(adClickAttributes);
    //    };
    //}

    //private void RegisterRewardedAdEventHandlers(RewardedAd ad, string adUnitId)
    //{
    //    ad.OnAdPaid += (AdValue adValue) =>
    //    {
    //        ImpressionAttributes impressionAttributes = new ImpressionAttributes
    //        {
    //            ad_platform = "AdMob",
    //            ad_id = adUnitId,
    //            ad_type = 1,
    //            ad_ecpm = adValue.Value / 1000.0,
    //            currency_type = adValue.CurrencyCode,
    //            mediation_platform = "AdMob",
    //            is_rendered = true
    //        };
    //        SolarEngine.Analytics.trackAdImpression(impressionAttributes);
    //    };
    //    ad.OnAdClicked += () =>
    //    {
    //        AdClickAttributes adClickAttributes = new AdClickAttributes
    //        {
    //            ad_platform = "AdMob",
    //            mediation_platform = "AdMob",
    //            ad_id = adUnitId,
    //            ad_type = 1
    //        };
    //        SolarEngine.Analytics.trackAdClick(adClickAttributes);
    //    };
    //    // ADDED: Auto-reload for rewarded ad to ensure one is available
    //   // ad.OnAdFullScreenContentClosed += () => RequestAdmobRewardBasedVideoAd();
    //    //ad.OnAdFullScreenContentFailed += (AdError error) => RequestAdmobRewardBasedVideoAd();
    //}

    //private void RegisterBannerEventHandlers(BannerView banner, string adUnitId, int adType)
    //{
    //    banner.OnAdPaid += (AdValue adValue) =>
    //    {
    //        ImpressionAttributes impressionAttributes = new ImpressionAttributes
    //        {
    //            ad_platform = "AdMob",
    //            ad_id = adUnitId,
    //            ad_type = adType,
    //            ad_ecpm = adValue.Value / 1000.0,
    //            currency_type = adValue.CurrencyCode,
    //            mediation_platform = "AdMob",
    //            is_rendered = true
    //        };
    //        SolarEngine.Analytics.trackAdImpression(impressionAttributes);
    //    };
    //    banner.OnAdClicked += () =>
    //    {
    //        AdClickAttributes adClickAttributes = new AdClickAttributes
    //        {
    //            ad_platform = "AdMob",
    //            mediation_platform = "AdMob",
    //            ad_id = adUnitId,
    //            ad_type = adType
    //        };
    //        SolarEngine.Analytics.trackAdClick(adClickAttributes);
    //    };
    //}

    //#endregion       // Solar Engine 04    That is the 


    #region Interstital_01


    private string _adUnitId1;

    public void Request_Inter_01()
    {
        //For Test ads strings
#if UNITY_ANDROID
        _adUnitId1 = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IOS
    _adUnitId1  = "ca-app-pub-3940256099942544/4411468910";
#endif

        if (adsRemoved) return;
        if (!isTestAds)
        {
            if (Inters_ads_01 != null)
            {
                DestroyInter_01_Ad();
                //Inters_ads_01.Destroy();
                Inters_ads_01 = null;

            }
            Debug.Log("Loading interstitial ad.");
            var adRequest = new AdRequest();
            InterstitialAd.Load(interstitialAdUnitId1, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                    return;
                }
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                    return;
                }
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
                Inters_ads_01 = ad;

                //Add the Solar Engine RegisterAdEventHandler Here (that is the interstitial AD, Then the interstitial ad id we have taken above, Then the 3 For the Interstital)   // Solar Engine 05
                //RegisterInterstitialAdEventHandlers(ad, interstitialAdUnitId1, 3);    // Solar Engine 05

                RegisterEventHandlers(ad);
            });
        }
        else
        {
            if (Inters_ads_01 != null)
            {
                DestroyInter_01_Ad();
                //Inters_ads_01.Destroy();
                Inters_ads_01 = null;
            }
            Debug.Log("Loading interstitial ad.");
            var adRequest = new AdRequest();
            InterstitialAd.Load(_adUnitId1, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                //Debug.LogError("This is the test ads inters_ads_01" + _adUnitId1);
                if (error != null)
                {
                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                    return;

                }
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                    return;
                }
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
                Inters_ads_01 = ad;
                RegisterEventHandlers(ad);
            });

        }
    }
    /// Shows the ad.
    public void ShowInter_01_Ad()
    {
        if (adsRemoved) { Debug.Log("Inter_01 blocked – ads removed"); return; }
        if (Inters_ads_01 != null && Inters_ads_01.CanShowAd()) Inters_ads_01.Show();
        //else ShowInter_02_Ad();
    }
    /// Destroys the ad.
    public void DestroyInter_01_Ad()
    {
        if (Inters_ads_01 != null)
        {
            Debug.Log("Destroying interstitial ad.");
            Inters_ads_01.Destroy();
            Inters_ads_01 = null;
        }
    }
    /// Logs the ResponseInfo.
    public void LogResponseInfo()
    {
        if (Inters_ads_01 != null)
        {
            var responseInfo = Inters_ads_01.GetResponseInfo();
            UnityEngine.Debug.Log(responseInfo);
        }
    }
    private void RegisterEventHandlers(InterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));

        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            Request_Inter_01();
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content with error : "
                + error);
            Request_Inter_01();
        };
    }

    #endregion

//    #region Interstital_02

//    private string _adUnitId2;
//    /// Loads the ad.
//    public void Request_Inter_02()
//    {
//#if UNITY_ANDROID
//        _adUnitId2 = "ca-app-pub-3940256099942544/1033173712";
//#elif UNITY_IOS
//    _adUnitId2  = "ca-app-pub-3940256099942544/4411468910";
//#endif
//        if (adsRemoved) return;

//        if (!isTestAds)
//        {
//            if (Inters_ads_02 != null)
//            {
//                DestroyInter_02_Ad();
//                //Inters_ads_02.Destroy();
//                Inters_ads_02 = null;
//            }
//            Debug.Log("Loading interstitial ad.");
//            var adRequest = new AdRequest();
//            InterstitialAd.Load(interstitialAdUnitId2, adRequest, (InterstitialAd ad, LoadAdError error) =>
//            {
//                if (error != null)
//                {
//                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
//                    return;
//                }
//                if (ad == null)
//                {
//                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
//                    return;
//                }
//                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
//                Inters_ads_02 = ad;

//                //Add the Solar Engine RegisterAdEventHandler Here (that is the interstitial AD, Then the interstitial ad id we have taken above, Then the 3 For the Interstital)   // Solar Engine 06

//               // RegisterInterstitialAdEventHandlers(ad, interstitialAdUnitId2, 3);


//                RegisterEventHandlers_02(ad);
//            });
//        }
//        else
//        {
//            if (Inters_ads_02 != null)
//            {
//                DestroyInter_02_Ad();
//                //Inters_ads_02.Destroy();
//                Inters_ads_02 = null;
//            }
//            Debug.Log("Loading interstitial ad.");
//            var adRequest = new AdRequest();
//            InterstitialAd.Load(_adUnitId2, adRequest, (InterstitialAd ad, LoadAdError error) =>
//            {
//                //Debug.LogError("This is the test ads inters_ads_02" + _adUnitId2);
//                if (error != null)
//                {
//                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
//                    return;
//                }
//                if (ad == null)
//                {
//                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
//                    return;
//                }
//                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
//                Inters_ads_02 = ad;

//                RegisterEventHandlers_02(ad);
//            });
//        }
//    }

//    /// <summary>
//    /// Shows the ad.
//    /// </summary>
//    public void ShowInter_02_Ad()
//    {
//        if (adsRemoved) { Debug.Log("Inter_02 blocked – ads removed"); return; }
//        if (Inters_ads_02 != null && Inters_ads_02.CanShowAd()) Inters_ads_02.Show();
//    }

//    /// <summary>
//    /// Destroys the ad.
//    /// </summary>
//    public void DestroyInter_02_Ad()
//    {
//        if (Inters_ads_02 != null)
//        {
//            Debug.Log("Destroying interstitial ad.");
//            Inters_ads_02.Destroy();
//            Inters_ads_02 = null;
//        }

//        // Inform the UI that the ad is not ready.
//        //AdLoadedStatus2?.SetActive(false);
//    }

//    /// <summary>
//    /// Logs the ResponseInfo.
//    /// </summary>
//    public void LogResponseInfo_02()
//    {
//        if (Inters_ads_02 != null)
//        {
//            var responseInfo = Inters_ads_02.GetResponseInfo();
//            UnityEngine.Debug.Log(responseInfo);
//        }
//    }

//    private void RegisterEventHandlers_02(InterstitialAd ad)
//    {
//        // Raised when the ad is estimated to have earned money.
//        ad.OnAdPaid += (AdValue adValue) =>
//        {
//            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
//                adValue.Value,
//                adValue.CurrencyCode));
//        };
//        // Raised when an impression is recorded for an ad.
//        ad.OnAdImpressionRecorded += () =>
//        {
//            Debug.Log("Interstitial ad recorded an impression.");
//        };
//        // Raised when a click is recorded for an ad.
//        ad.OnAdClicked += () =>
//        {
//            Debug.Log("Interstitial ad was clicked.");
//        };
//        // Raised when an ad opened full screen content.
//        ad.OnAdFullScreenContentOpened += () =>
//        {
//            Debug.Log("Interstitial ad full screen content opened.");
//        };
//        // Raised when the ad closed full screen content.
//        ad.OnAdFullScreenContentClosed += () =>
//        {
//            Debug.Log("Interstitial ad full screen content closed.");
//            Request_Inter_02();
//        };
//        // Raised when the ad failed to open full screen content.
//        ad.OnAdFullScreenContentFailed += (AdError error) =>
//        {
//            Debug.LogError("Interstitial ad failed to open full screen content with error : "
//                + error);
//            Request_Inter_02();
//        };
//    }

//    #endregion

    #region Interstital_03

    /// <summary>
    /// Loads the ad.
    /// </summary>
    private string _adUnitId3;
    public void Request_Inter_03()
    {

#if UNITY_ANDROID
        _adUnitId3 = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IOS
    _adUnitId3  = "ca-app-pub-3940256099942544/4411468910";
#endif

        if (adsRemoved) return;

        if (!isTestAds)
        {
            if (Inters_ads_03 != null)
            {
                DestroyInter_03_Ad();
                //Inters_ads_03.Destroy();
                Inters_ads_03 = null;
            }


            Debug.Log("Loading interstitial ad.");
            var adRequest = new AdRequest();
            InterstitialAd.Load(interstitialAdUnitId3, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                    return;
                }
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                    return;
                }
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
                Inters_ads_03 = ad;


                //Add the Solar Engine RegisterAdEventHandler Here (that is the interstitial AD, Then the interstitial ad id we have taken above, Then the 3 For the Interstital)   // Solar Engine 07

               // RegisterInterstitialAdEventHandlers(ad, interstitialAdUnitId3, 3);

                RegisterEventHandlers_03(ad);
            });
        }
        else
        {
            if (Inters_ads_03 != null)
            {
                DestroyInter_03_Ad();
                //Inters_ads_03.Destroy();
                Inters_ads_03 = null;
            }


            Debug.Log("Loading test 3 interstitial ad.");
            var adRequest = new AdRequest();
            InterstitialAd.Load(_adUnitId3, adRequest, (InterstitialAd ad, LoadAdError error) =>
            {
                //Debug.LogError("This is the test ads inters_ads_03" + _adUnitId3);
                if (error != null)
                {
                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
                    return;
                }
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
                    return;
                }
                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
                Inters_ads_03 = ad;
                RegisterEventHandlers_03(ad);
            });
        }
    }

    /// <summary>
    /// Shows the ad.
    /// </summary>
    public void ShowInter_03_Ad()
    {
        if (adsRemoved) { Debug.Log("Inter_03 blocked – ads removed"); return; }
        if (Inters_ads_03 != null && Inters_ads_03.CanShowAd()) Inters_ads_03.Show();
        //else ShowInter_04_Ad();
    }

    /// <summary>
    /// Destroys the ad.
    /// </summary>
    public void DestroyInter_03_Ad()
    {
        if (Inters_ads_03 != null)
        {
            Debug.Log("Destroying interstitial ad.");
            Inters_ads_03.Destroy();
            Inters_ads_03 = null;
        }

        
    }

    /// <summary>
    /// Logs the ResponseInfo.
    /// </summary>
    public void LogResponseInfo_03()
    {
        if (Inters_ads_03 != null)
        {
            var responseInfo = Inters_ads_03.GetResponseInfo();
            UnityEngine.Debug.Log(responseInfo);
        }
    }

    private void RegisterEventHandlers_03(InterstitialAd ad)
    {
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            Request_Inter_03();
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content with error : "
                + error);
            Request_Inter_03();
        };
    }

    #endregion

//    #region Interstital_04

//    /// <summary>
//    /// Loads the ad.
//    /// </summary>
//    private string _adUnitId4;
//    //private object interstitial4;

//    public void Request_Inter_04()
//    {

//#if UNITY_ANDROID
//    _adUnitId4 = "ca-app-pub-3940256099942544/1033173712";
//#elif UNITY_IOS
//    _adUnitId4  = "ca-app-pub-3940256099942544/4411468910";
//#endif


//        if (adsRemoved) return;
//        if (!isTestAds)
//        {
//            if (Inters_ads_04 != null)
//            {
//                DestroyInter_04_Ad();
//                // Inters_ads_04.Destroy();
//                Inters_ads_04 = null;
//            }

//            Debug.Log("Loading interstitial ad.");

//            // Create our request used to load the ad.
//            var adRequest = new AdRequest();

//            // Send the request to load the ad.
//            InterstitialAd.Load(interstitialAdUnitId4, adRequest, (InterstitialAd ad, LoadAdError error) =>
//            {
//                // If the operation failed with a reason.
//                if (error != null)
//                {
//                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
//                    return;
//                }
//                // If the operation failed for unknown reasons.
//                // This is an unexpected error, please report this bug if it happens.
//                if (ad == null)
//                {
//                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
//                    return;
//                }

//                // The operation completed successfully.
//                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
//                Inters_ads_04 = ad;

//                //Add the Solar Engine RegisterAdEventHandler Here (that is the interstitial AD, Then the interstitial ad id we have taken above, Then the 3 For the Interstital)   // Solar Engine 08


//                //RegisterInterstitialAdEventHandlers(ad, interstitialAdUnitId4, 3);

//                // Register to ad events to extend functionality.
//                RegisterEventHandlers_04(ad);

//                // Inform the UI that the ad is ready.
//                //AdLoadedStatus2?.SetActive(true);
//            });
//        }
//        else
//        {
//            if (Inters_ads_04 != null)
//            {
//                DestroyInter_04_Ad();
//                //Inters_ads_04.Destroy();
//                Inters_ads_04 = null;
//            }

//            Debug.Log("Loading tests interstitial ad.");

//            // Create our request used to load the ad.
//            var adRequest = new AdRequest();

//            // Send the request to load the ad.
//            InterstitialAd.Load(_adUnitId4, adRequest, (InterstitialAd ad, LoadAdError error) =>
//            {
//               // Debug.LogError("This is the test ads inters_ads_04" + _adUnitId4);
//                // If the operation failed with a reason.
//                if (error != null)
//                {
//                    Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
//                    return;
//                }
//                // If the operation failed for unknown reasons.
//                // This is an unexpected error, please report this bug if it happens.
//                if (ad == null)
//                {
//                    Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
//                    return;
//                }

//                // The operation completed successfully.
//                Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
//                Inters_ads_04 = ad;

//                // Register to ad events to extend functionality.
//                RegisterEventHandlers_04(ad);

//                // Inform the UI that the ad is ready.
//                //AdLoadedStatus2?.SetActive(true);
//            });

//        }
//    }

//    /// <summary>
//    /// Shows the ad.
//    /// </summary>
//    public void ShowInter_04_Ad()
//    {
//        if (adsRemoved) { Debug.Log("Inter_04 blocked – ads removed"); return; }
//        if (Inters_ads_04 != null && Inters_ads_04.CanShowAd()) Inters_ads_04.Show();
//    }

//    /// <summary>
//    /// Destroys the ad.
//    /// </summary>
//    public void DestroyInter_04_Ad()
//    {
//        if (Inters_ads_04 != null)
//        {
//            Debug.Log("Destroying interstitial ad.");
//            Inters_ads_04.Destroy();
//            Inters_ads_04 = null;
//        }

//        // Inform the UI that the ad is not ready.
//        //AdLoadedStatus2?.SetActive(false);
//    }

//    /// <summary>
//    /// Logs the ResponseInfo.
//    /// </summary>
//    public void LogResponseInfo_04()
//    {
//        if (Inters_ads_04 != null)
//        {
//            var responseInfo = Inters_ads_04.GetResponseInfo();
//            UnityEngine.Debug.Log(responseInfo);
//        }
//    }

//    private void RegisterEventHandlers_04(InterstitialAd ad)
//    {
//        // Raised when the ad is estimated to have earned money.
//        ad.OnAdPaid += (AdValue adValue) =>
//        {
//            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
//                adValue.Value,
//                adValue.CurrencyCode));
//        };
//        // Raised when an impression is recorded for an ad.
//        ad.OnAdImpressionRecorded += () =>
//        {
//            Debug.Log("Interstitial ad recorded an impression.");
//        };
//        // Raised when a click is recorded for an ad.
//        ad.OnAdClicked += () =>
//        {
//            Debug.Log("Interstitial ad was clicked.");
//        };
//        // Raised when an ad opened full screen content.
//        ad.OnAdFullScreenContentOpened += () =>
//        {
//            Debug.Log("Interstitial ad full screen content opened.");
//        };
//        // Raised when the ad closed full screen content.
//        ad.OnAdFullScreenContentClosed += () =>
//        {
//            Debug.Log("Interstitial ad full screen content closed.");
//            Request_Inter_04();
//        };
//        // Raised when the ad failed to open full screen content.
//        ad.OnAdFullScreenContentFailed += (AdError error) =>
//        {
//            Debug.LogError("Interstitial ad failed to open full screen content with error : "
//                + error);
//            Request_Inter_04();
//        };
//    }

//#endregion

    #region Banner Big
    void RequestBannerBig()
    {
        if (adsRemoved) return;
        Debug.Log("Creating Big Banner");

        if (bannerViewBig != null)
        {
            // add the destroyBigBanner Function here
            DestroyAdBannerBig();
        }


        //if (isTestAds)
        //{
        //    bannerViewBig = new BannerView("ca-app-pub-3940256099942544/6300978111", AdSize.MediumRectangle, AdPosition.Center);
        //}
        //else
        //{
        //    // Real ads Ids here for the bigbanner
        //}
        // Call here the ListenToAdEvent

        bannerViewBig = new BannerView
            (
            isTestAds ? "ca-app-pub-3940256099942544/6300978111" : bannerAdUnitIdBig,
            AdSize.MediumRectangle,
            AdPosition.TopRight
            );

        //Add the Solar Engine RegisterAdEventHandler For banner Here (that is the banner View BIG, Then the Banner ad id we have taken above, Then the 5 For the Banner)   // Solar Engine 09


       // RegisterBannerEventHandlers(bannerViewBig, bannerAdUnitIdBig, 5);


        ListenToAdEventsBig();
        // --- THE MISSING FIX ---
        AdRequest adRequest = new AdRequest();
        bannerViewBig.LoadAd(adRequest);
        // -----------------------
        Debug.Log("Big Banner is Createrd");
    }
    public void ShowAdBannerBig()
    {
       
        if (adsRemoved) return;
        if (bannerViewBig != null) bannerViewBig.Show();
    }
    public void HideAdBannerBig()
    {
        if(bannerViewBig != null)
        {
            Debug.Log("Hiding Banner Big View");
            bannerViewBig.Hide();
        }
    }

    public void DestroyAdBannerBig()
    {
        if(bannerViewBig != null)
        {
            Debug.Log("Destroying BannerBig");
            bannerViewBig.Destroy();
            bannerViewBig = null;
        }
    }


    public void ListenToAdEventsBig()
    {
        bannerViewBig.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                + bannerViewBig.GetResponseInfo());
            
            // Inform the UI that the ad is ready.
            // AdLoadedStatus?.SetActive(true);
        };
        // Raised when an ad fails to load into the banner view.
        bannerViewBig.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : " + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerViewBig.OnAdPaid += (AdValue adValue) =>
        {
            // Debug.Log(String.Format("Banner view paid {0} {1}.",
            // adValue.Value,
            //  adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad.
        bannerViewBig.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        bannerViewBig.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        bannerViewBig.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        bannerViewBig.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }

    #endregion

    #region bannertop


    void RequestBannerTop()
    {
        if (adsRemoved) return;
        Debug.Log("Creating banner view.");
        if (bannerViewTop != null)
        {
            DestroyAdBannerTop();
        }
        // Create a 320x50 banner at top of the screen.
        //if (isTestAds)
        //{


        //    bannerViewTop = new BannerView("ca-app-pub-3940256099942544/6300978111", AdSize.Banner, AdPosition.Top);
        //}
        //else
        //{

        //}
        bannerViewTop = new BannerView
            (
                isTestAds ? "ca-app-pub-3940256099942544/6300978111" : bannerAdUnitIdTop,
                AdSize.Banner,
                AdPosition.Top
            );


        //Add the Solar Engine RegisterAdEventHandler For banner Here (that is the banner View TOP, Then the Banner ad id we have taken above, Then the 5 For the Banner)   // Solar Engine 10
        //RegisterBannerEventHandlers(bannerViewTop, bannerAdUnitIdTop, 5);

        // Listen to events the banner may raise.
        ListenToAdEvents();
        // --- THE MISSING FIX ---
        AdRequest adRequest = new AdRequest();
        bannerViewTop.LoadAd(adRequest);

        Debug.Log("Banner view created.");

    }
    public void ShowAdBannerTop()
    {
        if (bannerViewTop != null)
        {
            Debug.Log("Showing banner view.");
            bannerViewTop.Show();
        }
    }

    /// <summary>
    /// Hides the ad.
    /// </summary>
    public void HideAdBannerTop()
    {
        if (bannerViewTop != null)
        {
            Debug.Log("Hiding banner view.");
            bannerViewTop.Hide();
        }
    }
    public void DestroyAdBannerTop()
    {
        if (bannerViewTop != null)
        {
            Debug.Log("Destroying banner view.");
            bannerViewTop.Destroy();
            bannerViewTop = null;
        }

    }

    public void ListenToAdEvents()
    {
        bannerViewTop.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                + bannerViewTop.GetResponseInfo());

        };
        // Raised when an ad fails to load into the banner view.
        bannerViewTop.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : " + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerViewTop.OnAdPaid += (AdValue adValue) =>
        {
           // Debug.Log(String.Format("Banner view paid {0} {1}.",
               // adValue.Value,
              //  adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad.
        bannerViewTop.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        bannerViewTop.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        bannerViewTop.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        bannerViewTop.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }

    #endregion


    //    #region AppOpenAd

    //    public System.Action OnAppOpenClosed;

    //    public bool IsShowingAppOpenAd()
    //    {
    //        return isShowingAppOpenAd;
    //    }

    //    public void LoadAppOpenAd()
    //    {
    //        if (adsRemoved) return;

    //#if UNITY_ANDROID
    //    currentAppOpenAdUnitId = isTestAds 
    //        ? "ca-app-pub-3940256099942544/9257395921" 
    //        : appOpenAdUnitIdAndroid;
    //#elif UNITY_IOS
    //        currentAppOpenAdUnitId = isTestAds
    //            ? "ca-app-pub-3940256099942544/5575463023"
    //            : appOpenAdUnitIdIOS;
    //#endif

    //        Debug.Log("Loading App Open Ad...");

    //        var request = new AdRequest();

    //        AppOpenAd.Load(currentAppOpenAdUnitId, request, (AppOpenAd ad, LoadAdError error) =>
    //        {
    //            if (error != null || ad == null)
    //            {
    //                Debug.LogError("App Open failed to load: " + error);
    //                return;
    //            }

    //            Debug.Log("App Open Ad Loaded");
    //            appOpenAd = ad;

    //            RegisterAppOpenEvents(ad);

    //            // ✅ SHOW ON FIRST LAUNCH
    //            if (isFirstLaunch)
    //            {
    //                isFirstLaunch = false;
    //                StartCoroutine(ShowAppOpenWithDelay());

    //            }
    //        });
    //    }
    //    IEnumerator ShowAppOpenWithDelay()
    //    {
    //        yield return new WaitForSeconds(1.5f); // wait for orientation lock
    //        ShowAppOpenAd();
    //    }
    //    public void ShowAppOpenAd()
    //    {
    //        if (adsRemoved) return;

    //        if (appOpenAd != null && appOpenAd.CanShowAd() && !isShowingAppOpenAd)
    //        {
    //            Debug.Log("Showing App Open Ad");
    //            isShowingAppOpenAd = true;
    //            appOpenAd.Show();
    //        }
    //        else
    //        {
    //            Debug.Log("App Open not ready → Reloading");
    //            LoadAppOpenAd();
    //        }
    //    }


    //    private void RegisterAppOpenEvents(AppOpenAd ad)
    //    {
    //        ad.OnAdFullScreenContentOpened += () =>
    //        {
    //            Debug.Log("App Open Ad Opened");
    //        };

    //        ad.OnAdFullScreenContentClosed += () =>
    //        {
    //            Debug.Log("App Open Ad Closed");
    //            isShowingAppOpenAd = false;

    //            LoadAppOpenAd(); // preload next
    //        };

    //        ad.OnAdFullScreenContentFailed += (AdError error) =>
    //        {
    //            Debug.LogError("App Open failed to show: " + error);
    //            isShowingAppOpenAd = false;

    //            LoadAppOpenAd();
    //        };

    //        ad.OnAdPaid += (AdValue adValue) =>
    //        {
    //            Debug.Log($"App Open Paid {adValue.Value} {adValue.CurrencyCode}");
    //        };
    //    }

    //    private void OnApplicationPause(bool pause)
    //    {
    //        if (!pause && !isFirstLaunch)
    //        {
    //            ShowAppOpenAd();
    //        }
    //    }

    //    #endregion


    #region AppOpenAd

    public System.Action OnAppOpenClosed;

    public bool IsShowingAppOpenAd()
    {
        return isShowingAppOpenAd;
    }


    //    public void LoadAppOpenAd()
    //    {
    //        if (adsRemoved) return;

    //#if UNITY_ANDROID
    //        currentAppOpenAdUnitId = isTestAds
    //            ? "ca-app-pub-3940256099942544/9257395921"
    //            : appOpenAdUnitIdAndroid;
    //#elif UNITY_IOS
    //    currentAppOpenAdUnitId = isTestAds
    //        ? "ca-app-pub-3940256099942544/5575463023"
    //        : appOpenAdUnitIdIOS;
    //#endif

    //        Debug.Log("Loading App Open Ad...");

    //        var request = new AdRequest();

    //        AppOpenAd.Load(currentAppOpenAdUnitId, request, (AppOpenAd ad, LoadAdError error) =>
    //        {
    //            if (error != null || ad == null)
    //            {
    //                Debug.LogError("App Open failed to load: " + error);
    //                return;
    //            }

    //            Debug.Log("App Open Ad Loaded");
    //            appOpenAd = ad;

    //            RegisterAppOpenEvents(ad);

    //            // ✅ SHOW ON FIRST LAUNCH (UNCHANGED)
    //            if (isFirstLaunch)
    //            {
    //                isFirstLaunch = false;
    //                StartCoroutine(ShowAppOpenWithDelay());
    //            }
    //        });
    //    }


    public void LoadAppOpenAd()
    {
        if (adsRemoved)
        {
            Debug.Log("App Open skipped → Ads Removed");
            return;
        }

#if UNITY_ANDROID
        currentAppOpenAdUnitId = isTestAds
            ? "ca-app-pub-3940256099942544/9257395921"
            : appOpenAdUnitIdAndroid;
#elif UNITY_IOS
    currentAppOpenAdUnitId = isTestAds
        ? "ca-app-pub-3940256099942544/5575463023"
        : appOpenAdUnitIdIOS;
#endif

        Debug.Log("Loading App Open Ad with ID: " + currentAppOpenAdUnitId);

        var request = new AdRequest();

        AppOpenAd.Load(currentAppOpenAdUnitId, request, (AppOpenAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("❌ App Open failed to load: " + error);
                return;
            }

            Debug.Log("✅ App Open Ad Loaded");

            appOpenAd = ad;
            RegisterAppOpenEvents(ad);

            if (isFirstLaunch)
            {
                Debug.Log("🚀 First Launch → Showing App Open");
                isFirstLaunch = false;
                StartCoroutine(ShowAppOpenWithDelay());
            }
        });
    }
    IEnumerator ShowAppOpenWithDelay()
    {
        yield return new WaitForSeconds(1.5f);
        ShowAppOpenAd();
    }

    public void ShowAppOpenAd()
    {
        if (adsRemoved)
        {
            Debug.Log("App Open blocked → Ads Removed");
            return;
        }

        if (appOpenAd != null && appOpenAd.CanShowAd() && !isShowingAppOpenAd)
        {
            Debug.Log("🎬 Showing App Open Ad");
            isShowingAppOpenAd = true;
            appOpenAd.Show();
        }
        else
        {
            Debug.LogWarning("⚠️ App Open not ready");
            Debug.Log("Ad Null? " + (appOpenAd == null));
            Debug.Log("CanShow? " + (appOpenAd != null && appOpenAd.CanShowAd()));
            Debug.Log("Already Showing? " + isShowingAppOpenAd);

            LoadAppOpenAd();
        }
    }

    private void RegisterAppOpenEvents(AppOpenAd ad)
    {
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("App Open Ad Opened");
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("App Open Ad Closed");
            isShowingAppOpenAd = false;

            OnAppOpenClosed?.Invoke(); // ✅ NEW (for loading sync)

            LoadAppOpenAd(); // preload next
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("App Open failed to show: " + error);
            isShowingAppOpenAd = false;

            OnAppOpenClosed?.Invoke(); // ✅ NEW (fail-safe)

            LoadAppOpenAd();
        };

        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log($"App Open Paid {adValue.Value} {adValue.CurrencyCode}");
        };
    }

    private void OnApplicationPause(bool pause)
    {
        if (!pause && !isFirstLaunch)
        {
            ShowAppOpenAd();
        }
    }

    #endregion
}