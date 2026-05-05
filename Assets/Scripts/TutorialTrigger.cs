using UnityEngine;

public class TutorialInteractionBridge : MonoBehaviour
{
    public enum Type { Gun, CombatZone, Ammo }
    public Type interactionType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            switch (interactionType)
            {
                case Type.Gun:
                    TutorialManager.Instance.OnGunTriggered();
                    break;
                case Type.CombatZone:
                    TutorialManager.Instance.OnCombatZoneEntered();
                    break;
            }
        }
    }

    private void OnDisable()
    {
        // For Opsive items that vanish when picked up
        if (interactionType == Type.Ammo && TutorialManager.Instance != null)
        {
            TutorialManager.Instance.OnAmmoPicked();
        }
    }
}