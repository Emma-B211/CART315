
using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [Header("Room Settings")]
    public int roomNumber = 1;

    [Header("Door Components")]
    public Collider doorBlocker;
    public Collider passageTrigger;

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

        if (passageTrigger != null)
            passageTrigger.enabled = true;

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

        if (passageTrigger != null)
            passageTrigger.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!unlocked)
            return;

        if (other.CompareTag("Player"))
        {
            if (manager != null)
                manager.EnterNextRoom(roomNumber);
        }
    }
}
