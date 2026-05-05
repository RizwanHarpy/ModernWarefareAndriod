using UnityEngine;
using System.Collections.Generic;

public class CaptureZoneGroupObjective : ObjectiveBase
{
    [Header("Zone Configuration")]
    public List<CaptureZone> zones = new List<CaptureZone>();
    public int requiredToCapture = 2;

    [Header("Status (Info Only)")]
    public int currentCapturedCount = 0;

    void Update()
    {
        if (isCompleted) return;
        int count = 0;
        CaptureZone nextTargetZone = null;

        foreach (var zone in zones)
        {
            if (zone.currentOwner == CaptureZone.ZoneOwner.Player) count++;
            else if (nextTargetZone == null) nextTargetZone = zone;
        }

        currentCapturedCount = count;

        // Update path to the next checkpoint specifically
        if (nextTargetZone != null && nextTargetZone.navigationPoint != null)
        {
            if (OpenModeGameManager.Instance) OpenModeGameManager.Instance.UpdateNavigation(nextTargetZone.navigationPoint);
        }

        if (currentCapturedCount >= requiredToCapture)
        {
            isCompleted = true;
            if (OpenModeGameManager.Instance) OpenModeGameManager.Instance.CheckMissionStatus();
        }
    }
}