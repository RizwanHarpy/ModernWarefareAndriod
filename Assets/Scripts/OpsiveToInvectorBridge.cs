//using UnityEngine;
//using Opsive.Shared.Events;
//using Opsive.UltimateCharacterController.Traits;
//using Invector;
//using Invector.vCharacterController;

//public class OpsiveToInvectorBridge : MonoBehaviour
//{
//    private vHealthController m_InvectorHealth;
//    private bool m_HasTriggeredDeath = false;

//    void Awake()
//    {
//        m_InvectorHealth = GetComponent<vHealthController>();
//        EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>(gameObject, "OnHealthDamage", OnTakeDamage);

//        // Listen to Invector's death event locally
//        if (m_InvectorHealth != null)
//        {
//            m_InvectorHealth.onDead.AddListener(OnInvectorDeath);
//        }
//    }

//    private void OnTakeDamage(float amount, Vector3 position, Vector3 direction, GameObject attacker, Collider hitCollider)
//    {
//        if (m_InvectorHealth == null) return;

//        try
//        {
//            vDamage damage = new vDamage();
//            damage.damageValue = amount;
//            damage.hitPosition = position;
//            damage.hitReaction = true;
//            damage.force = direction * 10f;
//            if (attacker != null) damage.sender = attacker.transform;
//            damage.receiver = transform;
//            damage.damageType = "unarmed";

//            m_InvectorHealth.TakeDamage(damage);
//        }
//        catch (System.Exception e)
//        {
//            Debug.LogError("Bridge Error: " + e.Message);
//        }
//    }

//    // This is called automatically when the Invector AI dies
//    private void OnInvectorDeath(GameObject victim)
//    {
//        if (m_HasTriggeredDeath) return;
//        m_HasTriggeredDeath = true;

//        // Find the AppreciationManager in the scene and tell it to play
//        if (AppreciationManager.Instance != null)
//        {
//            AppreciationManager.Instance.TriggerAppreciation();
//        }
//    }

//    void OnDestroy()
//    {
//        EventHandler.UnregisterEvent<float, Vector3, Vector3, GameObject, Collider>(gameObject, "OnHealthDamage", OnTakeDamage);
//        if (m_InvectorHealth != null)
//        {
//            m_InvectorHealth.onDead.RemoveListener(OnInvectorDeath);
//        }
//    }
//}

using UnityEngine;
using Opsive.Shared.Events;
using Invector;
using Invector.vCharacterController;

public class OpsiveToInvectorBridge : MonoBehaviour
{
    private vHealthController m_InvectorHealth;

    void Awake()
    {
        m_InvectorHealth = GetComponent<vHealthController>();
        EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>(gameObject, "OnHealthDamage", OnTakeDamage);
    }

    private void OnTakeDamage(float amount, Vector3 position, Vector3 direction, GameObject attacker, Collider hitCollider)
    {
        if (m_InvectorHealth == null) return;

        vDamage damage = new vDamage();
        damage.damageValue = amount;
        damage.hitPosition = position;
        damage.sender = attacker != null ? attacker.transform : null;
        damage.force = direction * 5f;

        // --- BONE DETECTION LOGIC ---
        // Opsive hit the root capsule. We need to find if there is a bone (vDamageReceiver) 
        // near the hit position.
        vDamageReceiver targetReceiver = null;

        // Look for colliders in a small radius around the hit point
        Collider[] hitColliders = Physics.OverlapSphere(position, 0.15f);
        float closestDistance = float.MaxValue;

        foreach (var col in hitColliders)
        {
            // Only look for receivers that are children of THIS enemy
            if (col.transform.IsChildOf(this.transform))
            {
                var receiver = col.GetComponent<vDamageReceiver>();
                if (receiver != null)
                {
                    float dist = Vector3.Distance(position, col.bounds.center);
                    if (dist < closestDistance)
                    {
                        closestDistance = dist;
                        targetReceiver = receiver;
                    }
                }
            }
        }

        if (targetReceiver != null)
        {
            Debug.Log($"<color=green>[Bridge]</color> Redirecting damage to specific bone: {targetReceiver.gameObject.name}");
            targetReceiver.TakeDamage(damage);
        }
        else
        {
            Debug.Log("<color=white>[Bridge]</color> No specific bone found near hit. Damaging root health.");
            m_InvectorHealth.TakeDamage(damage);
        }
    }

    void OnDestroy()
    {
        EventHandler.UnregisterEvent<float, Vector3, Vector3, GameObject, Collider>(gameObject, "OnHealthDamage", OnTakeDamage);
    }
}