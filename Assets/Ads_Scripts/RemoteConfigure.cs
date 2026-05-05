using Firebase.Extensions;
using Firebase.RemoteConfig;
using System;
using System.Threading.Tasks;
using UnityEngine;

public class RemoteConfigure : MonoBehaviour
{


    private void Awake()
    {
        CheckRemoteConfigValues();
    }

    public Task CheckRemoteConfigValues()
    {
        Debug.Log("Fetching data...");
        Task fetchTask = FirebaseRemoteConfig.DefaultInstance.FetchAsync(TimeSpan.Zero);
        return fetchTask.ContinueWithOnMainThread(FetchComplete);
    }

    private void FetchComplete(Task fetchTask)
    {
        if (!fetchTask.IsCompleted)
        {
            Debug.LogError("Retrieval hasn't finished.");
            return;
        }

        var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
        var info = remoteConfig.Info;
        if (info.LastFetchStatus != LastFetchStatus.Success)
        {
            Debug.LogError($"{nameof(FetchComplete)} was unsuccessful\n{nameof(info.LastFetchStatus)}: {info.LastFetchStatus}");
            return;
        }

        remoteConfig.ActivateAsync().ContinueWithOnMainThread(task =>
        {
            Debug.Log($"Remote data loaded. Last fetch time {info.FetchTime}.");

            // 1. Fetch Strings from Firebase
            string configData = remoteConfig.GetValue("ads_level_fps").StringValue;
            string configData2 = remoteConfig.GetValue("app_version_fps").StringValue;
            string configdata3 = remoteConfig.GetValue("removeads_panelfps").StringValue;
            string configdata4 = remoteConfig.GetValue("show_subpanelfps").StringValue;
            string configdata5 = remoteConfig.GetValue("show_unlock_panelfps").StringValue;
            //string configdata6 = remoteConfig.GetValue("show_tryfreeBTN").StringValue;


            // 3. Version Check Logic
            if (Application.version == configData2)
            {
                PlayerPrefs.SetString("ads_level_grap", configData);
                PlayerPrefs.SetString("removeads_panelon", configdata3);
                PlayerPrefs.SetString("Show_subpanelingame", configdata4);
                PlayerPrefs.SetString("Show_unlock_panelingame", configdata5);
                //PlayerPrefs.SetString("Show_tryfreeBTN", configdata6);
            }
            else
            {
                // Default to "1" (Show) if version doesn't match
                PlayerPrefs.SetString("ads_level_grap", "1");
                PlayerPrefs.SetString("removeads_panelon", "1");
                PlayerPrefs.SetString("Show_subpanelingame", "1");
                PlayerPrefs.SetString("Show_unlock_panelingame", "1");
                //PlayerPrefs.SetString("Show_tryfreeBTN", "1");
            }

            PlayerPrefs.Save();
            Debug.Log("Remote Config values saved to PlayerPrefs.");
        });
    }
}