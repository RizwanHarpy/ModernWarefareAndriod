using UnityEngine;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.Inventory;

public class TutorialPickupObserver : MonoBehaviour
{
    private ItemPickup m_Pickup;

    void Awake() => m_Pickup = GetComponent<ItemPickup>();

    // We check if the object was destroyed or deactivated (Opsive hides them on pickup)
    void OnDisable()
    {
        if (TutorialManager.Instance != null && TutorialManager.Instance.currentStep == TutorialManager.TutorialStep.PickAmmo)
        {
            TutorialManager.Instance.OnAmmoPicked();
        }
    }
}