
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

    private void Start()
    {
        LockDoor();
    }

    public void UnlockDoor()
    {
        unlocked = true;

        if (doorBlocker != null)
            doorBlocker.enabled = false;

        if (closedDoor != null)
            closedDoor.SetActive(false);

        if (openDoor != null)
            openDoor.SetActive(true);

        Debug.Log("Room " + roomNumber + " door unlocked!");
    }

    public void LockDoor()
    {
        unlocked = false;

        if (doorBlocker != null)
            doorBlocker.enabled = true;

        if (closedDoor != null)
            closedDoor.SetActive(true);

        if (openDoor != null)
            openDoor.SetActive(false);
    }

    public bool IsUnlocked()
    {
        return unlocked;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (passageTrigger == null || !passageTrigger.enabled)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerPassedThrough(other);
    }

    public void PlayerPassedThrough(Collider other)
    {
        if (!unlocked)
        {
            Debug.Log("Room " + roomNumber + " door is still locked.");
            return;
        }

        if (manager != null)
            manager.EnterNextRoom(roomNumber);
        else
            Debug.LogError("RoomDoor: LabLoopManager is not assigned!");
    }
}
