using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdAvailableController : MonoBehaviour
{
    public bool DisableButtonOnAdNotAvailable;
    public bool ShowInterAfterDelay;
    public float DelayForInter = 2;


    private void OnEnable ()
    {
        if (PlayerPrefs.GetInt("AdsRemoved") != 1)
        {



            if (DisableButtonOnAdNotAvailable)
            {
                StartCoroutine(DisMe());
            }
            if (ShowInterAfterDelay)
            {
                StartCoroutine(ShowInterDelay());
            }
        }
        else
        {
            gameObject.SetActive(false);
        }
    }



    IEnumerator DisMe()
    {
        while (true)
        {
            print("Running");
            yield return null;
            //print(MediationManager.Instance.CheckRewardAvailable());
            //Status.text = MediationManager.Instance.CheckRewardAvailable().ToString();
            if (MediationManager.Instance.CheckRewardAvailable())
            {
                gameObject.SetActive(true);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

    }

    IEnumerator ShowInterDelay()
    {
        yield return new WaitForSeconds (DelayForInter);
        GetComponent<show_ads>().enabled = true;
    }
}
