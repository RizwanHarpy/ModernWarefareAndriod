using UnityEngine;

public class show_ads : MonoBehaviour
{
    public static show_ads instance;
    public bool isShowBannerTop;
    public bool isHideBannerTop;

    public bool isShowbannerBig;
    public bool isHideBannerBig;

    public bool isShowInter_MM;
    public bool isShowInter_GM;

    void Start()
    {
        // Force ads to OFF for testing
/*        PlayerPrefs.SetString("ads_level_grap", "1");
        PlayerPrefs.Save();
        Debug.Log("Testing: Ads are now OFF");*/
    }
    private void OnEnable()
    {
        instance = this;

        //Check Remote Config value "ads_level_grap" before showing
        //if (PlayerPrefs.GetString("ads_level_grap") == "1")
        //{
            if (isShowBannerTop) AdsControl._ins.ShowAdBannerTop();
            if (isShowbannerBig) AdsControl._ins.ShowAdBannerBig();
            if (isShowInter_MM) AdsControl._ins.ShowInter_01_Ad();
            if (isShowInter_GM) AdsControl._ins.ShowInter_03_Ad();
        //}

        // Hiding logic doesn't need the check
        if (isHideBannerTop) AdsControl._ins.HideAdBannerTop();
        if (isHideBannerBig) AdsControl._ins.HideAdBannerBig();
    }

    public void ShowGame_Inter()
    {
        // Added check so Remote Config can turn this off
        //if (PlayerPrefs.GetString("ads_level_grap") == "1")
        //{
            AdsControl._ins.ShowInter_03_Ad();
        //}
    }

    public void ShowMain_Inter()
    {
        // Added check so Remote Config can turn this off
        //if (PlayerPrefs.GetString("ads_level_grap") == "1")
        //{
            AdsControl._ins.ShowInter_01_Ad();
        //}
    }

    public static bool HasRemoveAds()
    {
        return PlayerPrefs.GetInt("removeads", 0) == 1;
    }
}