using UnityEngine;
using Opsive.UltimateCharacterController.Traits;
using Invector; // Matches the namespace in the script you provided

public class InvectorToOpsiveBridge : MonoBehaviour, vIDamageReceiver
{
    private Health m_OpsiveHealth;

    // Use 'OnReceiveDamage' (No 'v' at the start) to match your Invector version
    public OnReceiveDamage onStartReceiveDamage { get { return m_onReceiveDamage; } }
    public OnReceiveDamage onReceiveDamage { get { return m_onReceiveDamage; } }
    private OnReceiveDamage m_onReceiveDamage = new OnReceiveDamage();

    void Awake()
    {
        m_OpsiveHealth = GetComponent<Health>();
    }

    public void TakeDamage(vDamage damage)
    {
        if (m_OpsiveHealth != null)
        {
            // Send the AI damage value to the Opsive Health component
            m_OpsiveHealth.Damage(damage.damageValue);
        }
    }
}