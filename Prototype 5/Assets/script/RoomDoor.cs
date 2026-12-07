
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

    // Disable the physical door collision.
    if (doorBlocker != null)
    {
        doorBlocker.enabled = false;
    }

    // Hide the entire closed door model.
    if (closedDoor != null)
    {
        closedDoor.SetActive(false);
        Debug.Log("CLOSED DOOR HIDDEN: " + closedDoor.name);
    }
    else
    {
        Debug.LogError("Closed Door reference is missing!");
    }

    // Show the open door model.
    if (openDoor != null)
    {
        openDoor.SetActive(true);
        Debug.Log("OPEN DOOR DISPLAYED: " + openDoor.name);
    }
    else
    {
        Debug.LogError("Open Door reference is missing!");
    }

    // Keep passage trigger active.
    if (passageTrigger != null)
    {
        passageTrigger.gameObject.SetActive(true);
        passageTrigger.enabled = true;
    }

    Debug.Log("ROOM " + roomNumber + " DOOR OPENED!");
}


    public void PlayerPassedThrough()
    {
        if (!unlocked || manager == null)
            return;

        manager.EnterNextRoom(roomNumber);
    }
}
