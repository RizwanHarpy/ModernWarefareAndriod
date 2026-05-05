using UnityEngine;
using Invector;

public class HeadshotDetector : MonoBehaviour
{
    public void OnHeadshotTriggered(vDamage damage)
    {
        Debug.Log("<color=cyan>[Headshot]</color> Detected!");

        // 1. Trigger Global Audio and Text Feedback
        if (AppreciationManager.Instance != null)
        {
            AppreciationManager.Instance.TriggerHeadshotAppreciation();
        }

        // 2. Trigger Mode-Specific UI (Optional, if they have extra images/effects)
        if (OpenModeGameManager.Instance != null)
        {
            OpenModeGameManager.Instance.TriggerHeadshotUI();
        }
        else if (LevelManager.Instance != null)
        {
            LevelManager.Instance.TriggerHeadshotUI();
        }
        else if (TDMMinScoreManager.Instance != null)
        {
            TDMMinScoreManager.Instance.TriggerHeadshotUI();
        }
    }
}