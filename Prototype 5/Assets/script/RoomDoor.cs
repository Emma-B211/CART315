
using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [Header("Room Settings")]
    public int roomNumber = 1;

    [Header("Door Colliders")]
    public Collider doorBlocker;
    public Collider passageTrigger;

    [Header("Door Models")]
    public GameObject closedDoor;
    public GameObject openDoor;

    [Header("Puzzle Manager")]
    public LabLoopManager manager;

    private bool unlocked = false;

    public bool IsUnlocked
    {
        get { return unlocked; }
    }

    private void Awake()
    {
        LockDoor();
    }

    public void LockDoor()
    {
        unlocked = false;

        if (doorBlocker != null)
        {
            doorBlocker.gameObject.SetActive(true);
            doorBlocker.enabled = true;
        }

        // Keep the trigger component enabled, but it cannot
        // progress the player while the door is locked.
        if (passageTrigger != null)
        {
            passageTrigger.gameObject.SetActive(true);
            passageTrigger.enabled = true;
        }

        if (closedDoor != null)
            closedDoor.SetActive(true);

        if (openDoor != null)
            openDoor.SetActive(false);
    }

    


public void UnlockDoor()
{
    unlocked = true;

    // Remove the physical barrier.
    if (doorBlocker != null)
        doorBlocker.enabled = false;

    // Keep the passage trigger active.
    if (passageTrigger != null)
    {
        passageTrigger.gameObject.SetActive(true);
        passageTrigger.enabled = true;
    }

    Debug.Log(
        "ROOM " + roomNumber +
        " COMPLETED! PASSAGE UNLOCKED!"
    );
}


    public void PlayerPassedThrough()
{
    Debug.Log(
        "DOOR CHECK | Room: " + roomNumber +
        " | Unlocked: " + unlocked +
        " | Manager Assigned: " + (manager != null)
    );

    if (!unlocked)
    {
        Debug.LogWarning("DOOR IS STILL LOCKED!");
        return;
    }

    if (manager == null)
    {
        Debug.LogError("ROOM DOOR HAS NO LAB LOOP MANAGER!");
        return;
    }

    Debug.Log("CALLING LAB LOOP MANAGER!");

    manager.EnterNextRoom(roomNumber);
}
}
