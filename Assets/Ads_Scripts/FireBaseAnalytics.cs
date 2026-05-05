
//using System;
//using System.Threading.Tasks;
//using Firebase;
////using Firebase.Analytics;
//using UnityEngine;

//public class FireBaseAnalytics : MonoBehaviour
//{

//    private DependencyStatus dependencyStatus = DependencyStatus.UnavailableOther;

//    public static FireBaseAnalytics THIS;

//    private string deviceID;
//    private void Awake()
//    {
//        if (THIS == null)
//        {
//            THIS = this;
//            this.deviceID = SystemInfo.deviceUniqueIdentifier.ToString();
//            UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
//        }
//        else
//        {
//            UnityEngine.Object.Destroy(base.gameObject);
//        }
//    }

//    private void Start()
//    {
//        UnityEngine.Debug.Log("======================= init firebase");
//        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(delegate (Task<DependencyStatus> task)
//        {
//            this.dependencyStatus = task.Result;
//            if (this.dependencyStatus == DependencyStatus.Available)
//            {
//                this.InitializeFirebase();
//            }
//            else
//            {
//                UnityEngine.Debug.LogError("Could not resolve all Firebase dependencies: " + this.dependencyStatus);
//            }
//        });
//    }

//    private void InitializeFirebase()
//    {
//        UnityEngine.Debug.Log("Enable data collection");
//        FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
//        UnityEngine.Debug.Log("Set user property");
//        FirebaseAnalytics.SetUserProperty(FirebaseAnalytics.UserPropertySignUpMethod, "Facebook");
//        FirebaseAnalytics.SetUserId(this.deviceID);

//    }

//    public void AnalyticLogin()
//    {
//        UnityEngine.Debug.Log("Logging a login event");
//        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLogin);
//    }

//    public void AnalyticsByName(string name)
//    {
//        UnityEngine.Debug.Log("Logging a scene name , item name , any string name");
//        FirebaseAnalytics.LogEvent(name);
//    }


//    // Parametrized analytics logs events

//    public void AnalyticLevelup(int level)
//    {
//        UnityEngine.Debug.Log(level);
//        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelUp, new Parameter[]
//        {
//           new Parameter(FirebaseAnalytics.ParameterLevel, (long)level),
//           new Parameter(FirebaseAnalytics.ParameterCharacter, SystemInfo.deviceUniqueIdentifier + string.Empty)
//        });
//    }

//    public void AnalyticClickBuyIAP(string id)
//    {
//        FirebaseAnalytics.LogEvent("click_to_iap", FirebaseAnalytics.ParameterItemId, id);
//    }

//    public void AnalyticCancelBuyIAP(string id)
//    {
//        //FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventPurchaseRefund, FirebaseAnalytics.ParameterItemId, id);
//    }

//    public void AnalyticBuyItem(string id, int price)
//    {
//        FirebaseAnalytics.LogEvent("buy_item_by_coins", new Parameter[]
//        {
//           new Parameter(FirebaseAnalytics.ParameterItemName, id),
//           new Parameter(FirebaseAnalytics.ParameterPrice, (long)price)
//        });
//    }

//    public void AnalyticWatchVidReward(string id)
//    {
//        FirebaseAnalytics.LogEvent("watch_video_reward", new Parameter[]
//        {
//           new Parameter(FirebaseAnalytics.ParameterItemName, id)
//        });
//    }

//    public void AnalyticWatchVidContinueGame(string level)
//    {
//        FirebaseAnalytics.LogEvent("watch_vid_continue_game", "level_id", level + string.Empty);
//    }

//    public void AnalyticBuyContinueGame(string level)
//    {
//        FirebaseAnalytics.LogEvent("buy_continue_game", "level_id", level + string.Empty);
//    }

//    public void AnalyticLevelPassed(string level)
//    {
//        FirebaseAnalytics.LogEvent("level_passed", "level_id", level + string.Empty);
//    }

//    public void AnalyticLevelFailed(string level)
//    {
//        FirebaseAnalytics.LogEvent("level_failed", "level_id", level + string.Empty);
//    }

//    public void AnalyticCompletedMission(string id)
//    {
//        FirebaseAnalytics.LogEvent("completed_mission", "mission_id", id);
//    }

//    public void AnalyticCompletedAchievements(string id)
//    {
//        FirebaseAnalytics.LogEvent("completed_achievements", "achie_id", id);
//    }

//    public void AnalyticRewardDaily(string id)
//    {
//        FirebaseAnalytics.LogEvent("reward_daily", "day", id);
//    }

//    public void AnalyticOpenTreasure(string id)
//    {
//        FirebaseAnalytics.LogEvent("open_treasure", "treasue_", id);
//    }

//    public void AnalyticCompletedTutorial()
//    {
//        FirebaseAnalytics.LogEvent("completed_tutorial");
//    }

//    public void AnalyticRateUsFromGameLose()
//    {
//        FirebaseAnalytics.LogEvent("rate_us_from_game_lose");
//    }
//    public void AnalyticsManual(string s)
//    {
//        FirebaseAnalytics.LogEvent(s);

//    }

//}
