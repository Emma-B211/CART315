
using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [Header("Room Settings")]
    public int roomNumber = 1;

    [Header("Door Colliders")]
    public Collider doorBlocker;
    public Collider passageTrigger;

    [Header("Closed Door Objects")]
    public GameObject closedDoor;
    public GameObject closedDoorKnob;

    [Header("Open Door Object")]
    public GameObject openDoor;

    [Header("Puzzle Manager")]
    public LabLoopManager manager;

    private bool unlocked = false;
    private bool playerEntered = false;

    private void Start()
    {
        LockDoor();
    }

    public void UnlockDoor()
    {
        if (unlocked)
            return;

        unlocked = true;

        Debug.Log("Unlocking Room " + roomNumber);

        // Remove physical door collision.
        if (doorBlocker != null)
            doorBlocker.enabled = false;

        // Hide closed door.
        if (closedDoor != null)
            closedDoor.SetActive(false);

        // Hide closed door knob.
        if (closedDoorKnob != null)
            closedDoorKnob.SetActive(false);

        // Display open door.
        if (openDoor != null)
            openDoor.SetActive(true);

        // Allow player to pass through.
        if (passageTrigger != null)
            passageTrigger.enabled = true;

        Debug.Log("ROOM " + roomNumber + " DOOR OPENED!");
    }

    public void LockDoor()
    {
        unlocked = false;
        playerEntered = false;

        // Restore door collision.
        if (doorBlocker != null)
            doorBlocker.enabled = true;

        // Display closed door.
        if (closedDoor != null)
            closedDoor.SetActive(true);

        if (closedDoorKnob != null)
            closedDoorKnob.SetActive(true);

        // Hide open door.
        if (openDoor != null)
            openDoor.SetActive(false);

        // Disable passage trigger.
        if (passageTrigger != null)
            passageTrigger.enabled = false;
    }

    public bool IsUnlocked()
    {
        return unlocked;
    }

    public void PlayerPassedThrough(Collider other)
    {
        if (!unlocked || playerEntered)
            return;

        Transform playerRoot = other.transform.root;

        if (!other.CompareTag("Player") &&
            !playerRoot.CompareTag("Player"))
            return;

        playerEntered = true;

        Debug.Log("Player passed through Room " + roomNumber);

        if (manager != null)
            manager.EnterNextRoom(roomNumber);
        else
            Debug.LogError("LabLoopManager is missing!");
    }
}
