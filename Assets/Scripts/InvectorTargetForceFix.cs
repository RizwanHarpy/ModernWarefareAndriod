//using UnityEngine;
//using System.Reflection;
//using Invector.vCharacterController.AI;

//public class InvectorTargetForceFix : MonoBehaviour
//{
//    private vControlAIShooter ai;
//    private FieldInfo hasPositionField;
//    private PropertyInfo lastPositionProperty;

//    // The target we have successfully "locked" onto
//    private Transform lockedTarget;

//    void Awake()
//    {
//        ai = GetComponent<vControlAIShooter>();

//        // Access Invector's internal state variables
//        hasPositionField = typeof(vControlAI).GetField("_hasPositionOfTheTarget", BindingFlags.Instance | BindingFlags.NonPublic);
//        lastPositionProperty = typeof(vControlAI).GetProperty("lastTargetPosition", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
//    }

//    void LateUpdate() // Use LateUpdate to override values AFTER the AI's internal update runs
//    {
//        if (ai == null) return;

//        // 1. If we don't have a locked target yet, wait until line of sight is clear
//        if (lockedTarget == null && ai.targetInLineOfSight && ai.currentTarget.transform != null)
//        {
//            lockedTarget = ai.currentTarget.transform;
//            Debug.Log($"AI {gameObject.name} has FIXED target: {lockedTarget.name}");
//        }

//        // 2. If we have a locked target, FORCE the AI to keep it
//        if (lockedTarget != null)
//        {
//            // Ensure the current target is still our locked target
//            if (ai.currentTarget.transform != lockedTarget)
//            {
//                ai.SetCurrentTarget(lockedTarget);
//            }

//            // Force the 'Lost' status to false so the AI doesn't go into "Search" or "Idle" mode
//            ai.currentTarget.isLost = false;

//            // Force internal position tracking
//            hasPositionField.SetValue(ai, true);
//            lastPositionProperty.SetValue(ai, lockedTarget.position);

//            // Keep the AI in "Combat" or "Chase" state by ensuring it thinks it sees the target
//            // Note: targetInLineOfSight is a bool, we can't always force it because it's calculated in vControlAI,
//            // but by forcing 'isLost = false' and 'hasPosition = true', the FSM will stay in Chase/Attack.
//        }
//    }

//    // Optional: Method to clear the lock if the target dies or you want to reset the AI
//    public void ResetTargetLock()
//    {
//        lockedTarget = null;
//    }
//}

using UnityEngine;
using System.Reflection;
using Invector.vCharacterController.AI;

public class InvectorTargetForceFix : MonoBehaviour
{
    private vControlAIShooter ai;

    // Target Lock Fields
    private FieldInfo hasPositionField;
    private PropertyInfo lastPositionProperty;
    private Transform lockedTarget;

    // Hit Reaction Fields
    private FieldInfo isReactingField;
    private FieldInfo stopMoveField;

    void Awake()
    {
        ai = GetComponent<vControlAIShooter>();
        if (ai == null) return;

        // Use typeof(vControlAI) because these variables are defined in the base class
        System.Type aiType = typeof(vControlAI);

        // 1. Setup Reflection for Target Lock
        hasPositionField = aiType.GetField("_hasPositionOfTheTarget", BindingFlags.Instance | BindingFlags.NonPublic);
        lastPositionProperty = aiType.GetProperty("lastTargetPosition", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        // 2. Setup Reflection for Hit Reactions
        // We check for both underscored and non-underscored names to support all Invector versions
        isReactingField = aiType.GetField("isReacting", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                          ?? aiType.GetField("_isReacting", BindingFlags.Instance | BindingFlags.NonPublic);

        stopMoveField = aiType.GetField("stopMoveOnDamage", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                        ?? aiType.GetField("_stopMoveOnDamage", BindingFlags.Instance | BindingFlags.NonPublic);
    }

    void LateUpdate()
    {
        if (ai == null) return;

        // --- PART 1: FORCE THE TARGET TO BE FIXED ---
        // Once seen, the target is "Locked"
        if (lockedTarget == null && ai.targetInLineOfSight && ai.currentTarget.transform != null)
        {
            lockedTarget = ai.currentTarget.transform;
        }

        if (lockedTarget != null)
        {
            // Re-assign target if AI tries to clear it
            if (ai.currentTarget.transform != lockedTarget)
            {
                ai.SetCurrentTarget(lockedTarget);
            }

            ai.currentTarget.isLost = false;

            // Force the AI to "know" where the target is even through walls
            if (hasPositionField != null) hasPositionField.SetValue(ai, true);
            if (lastPositionProperty != null) lastPositionProperty.SetValue(ai, lockedTarget.position);
        }

        // --- PART 2: STOP HIT REACTIONS (ANTI-FLINCH) ---

        // Force the boolean flags to false so logic doesn't pause
        if (isReactingField != null) isReactingField.SetValue(ai, false);
        if (stopMoveField != null) stopMoveField.SetValue(ai, false);

        // Invector's Shooter AI uses 'customAction' to stop shooting during hits
        ai.customAction = false;

        // Clear Animator Triggers every frame so the transitions never fire
        if (ai.animator != null)
        {
            ai.animator.ResetTrigger("TriggerReaction");
            ai.animator.ResetTrigger("TriggerRecoil");
            ai.animator.SetInteger("ReactionID", -1);
        }
    }

    // Call this if you want the AI to be able to look for a new target
    public void UnlockTarget()
    {
        lockedTarget = null;
    }
}