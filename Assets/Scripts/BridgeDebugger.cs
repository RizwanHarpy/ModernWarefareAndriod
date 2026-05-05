using UnityEngine;
using Opsive.Shared.Events;

public class BridgeDebugger : MonoBehaviour
{
    void Awake()
    {
        // This listens for any Opsive damage hitting this object
        EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>(gameObject, "OnHealthDamage", (amount, pos, dir, attacker, col) => {
            Debug.Log("<color=green>OPSIVE HIT DETECTED!</color> Amount: " + amount + " from: " + attacker.name);
        });
    }

    // Invector Detection Check
    void Update()
    {
        var ai = GetComponent<Invector.vCharacterController.AI.vControlAIShooter>();
        if (ai != null && ai.currentTarget.transform != null)
        {
            Debug.Log("<color=blue>AI IS DETECTING TARGET:</color> " + ai.currentTarget.transform.name);
        }
    }
}