using UnityEngine;
using Invector;
using Invector.vCharacterController;

public class TDMKillTracker : MonoBehaviour
{
    void Start()
    {
        var health = GetComponent<vHealthController>();
        if (health != null)
        {
            // When this enemy dies, tell the Manager to add a kill to the session
            health.onDead.AddListener((obj) => {
                if (TDMMinScoreManager.Instance != null)
                    TDMMinScoreManager.Instance.AddKill();
            });
        }
    }
}