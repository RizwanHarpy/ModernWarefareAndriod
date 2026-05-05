using UnityEngine;
using UnityEngine.UI;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Items;

public class WeaponSelector : MonoBehaviour
{
    [Header("Weapon Configuration")]
    public ItemDefinitionBase itemDefinition;
    public int categoryIndex = 0;
    public bool forceImmediate = false;

    [Header("UI Feedback")]
    public GameObject selectionHighlighter; // Assign an "Outline" or "Highlight" image here
    public int gunIndex; // Set this to 0, 1, 2, 3 in inspector

    private GameObject m_Player;

    //public void SelectWeapon()
    //{
    //    EquipThisWeapon(forceImmediate);

    //    // Save selection in-game so it persists if we restart
    //    PlayerPrefs.SetInt("SelectedGunIndex", gunIndex);
    //    PlayerPrefs.Save();

    //    // Update UI Highlights in LevelManager
    //    LevelManager.Instance.UpdateGunButtonsUI();

    //    // Close panel and resume
    //    LevelManager.Instance.ClosedWeaponSelector();
    //}
    public void SelectWeapon()
    {
        EquipThisWeapon(forceImmediate);

        // Save selection
        PlayerPrefs.SetInt("SelectedGunIndex", gunIndex);
        PlayerPrefs.Save();

        if (TutorialManager.Instance != null)
        {
            // 1. Tell TutorialManager to refresh the highlights in the UI
            TutorialManager.Instance.UpdateTutorialGunButtonsUI();

            // 2. Tell TutorialManager a weapon was picked (to move to 'Close Inventory' step)
            TutorialManager.Instance.OnWeaponSelected();

            // 3. Use TutorialManager's function to hide the panel
            TutorialManager.Instance.ClosedWeaponSelector();
        }
        else if (LevelManager.Instance != null)
        {
            // This part runs in your normal levels
            LevelManager.Instance.UpdateGunButtonsUI();
            LevelManager.Instance.ClosedWeaponSelector();
        }
    }

    public void EquipThisWeapon(bool immediate)
    {
        if (m_Player == null)
        {
            m_Player = GameObject.FindWithTag("Player");
            if (m_Player == null) return;
        }

        var locomotionComp = m_Player.GetComponent<UltimateCharacterLocomotion>();
        var itemSetManager = m_Player.GetComponent<ItemSetManagerBase>();
        var inventory = m_Player.GetComponent<InventoryBase>();

        if (itemDefinition == null) return;

        IItemIdentifier itemIdentifier = itemDefinition.CreateItemIdentifier();
        if (inventory.GetItemIdentifierAmount(itemIdentifier) <= 0)
        {
            inventory.Pickup(itemIdentifier, 1, -1, true, true);
        }

        int targetIndex = -1;
        var itemSetList = itemSetManager.CategoryItemSets[categoryIndex].ItemSetList;
        for (int i = 0; i < itemSetList.Count; i++)
        {
            for (int j = 0; j < itemSetList[i].Slots.Length; j++)
            {
                if (itemSetList[i].Slots[j] == itemDefinition)
                {
                    targetIndex = i;
                    break;
                }
            }
            if (targetIndex != -1) break;
        }

        if (targetIndex != -1)
        {
            var equipAbilities = locomotionComp.GetAbilities<EquipUnequip>();
            foreach (var ability in equipAbilities)
            {
                if (ability.ItemSetCategoryIndex == categoryIndex)
                {
                    ability.StartEquipUnequip(targetIndex, immediate);
                }
            }
        }
    }
}