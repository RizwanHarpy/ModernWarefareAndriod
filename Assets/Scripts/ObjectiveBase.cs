using UnityEngine;

// This script stays in your Assets folder as a base template.
public abstract class ObjectiveBase : MonoBehaviour
{
    public string objectiveName;
    public bool isCompleted = false;

    // --- NEW: Slot for the Navmesh Target (Your Cube/Marker) ---
    public Transform navigationPoint;
    // This is the function the LevelManager will call to see if the player is done.
    public virtual bool IsTaskDone() { return isCompleted; }
}