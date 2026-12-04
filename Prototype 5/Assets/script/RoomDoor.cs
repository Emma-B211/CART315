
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
    private bool playerEntered = false;

    public void UnlockDoor()
    {
        if (unlocked)
            return;

        unlocked = true;

        if (doorBlocker != null)
            doorBlocker.enabled = false;

        if (closedDoor != null)
            closedDoor.SetActive(false);

        if (openDoor != null)
            openDoor.SetActive(true);

        if (passageTrigger != null)
            passageTrigger.enabled = true;

        Debug.Log("Room " + roomNumber + " door unlocked!");
    }

    public void LockDoor()
    {
        unlocked = false;
        playerEntered = false;

        if (doorBlocker != null)
            doorBlocker.enabled = true;

        if (closedDoor != null)
            closedDoor.SetActive(true);

        if (openDoor != null)
            openDoor.SetActive(false);

        if (passageTrigger != null)
            passageTrigger.enabled = false;
    }

    public void PlayerPassedThrough(Collider other)
    {
        if (!unlocked || playerEntered)
            return;

        if (!other.CompareTag("Player"))
            return;

        playerEntered = true;

        Debug.Log("Player passed through Room " + roomNumber);

        if (manager != null)
            manager.EnterNextRoom(roomNumber);
        else
            Debug.LogError("LabLoopManager is missing!");
    }
}
