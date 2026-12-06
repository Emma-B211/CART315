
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

        if (passageTrigger != null)
        {
            passageTrigger.gameObject.SetActive(true);
            passageTrigger.enabled = true;
        }

        if (closedDoor != null)
            closedDoor.SetActive(true);

        if (openDoor != null)
            openDoor.SetActive(false);

        Debug.Log("Room " + roomNumber + " door locked.");
    }

  
public void UnlockDoor()
{
    Debug.Log("UNLOCK DOOR CALLED: " + gameObject.name);

    unlocked = true;

    if (doorBlocker != null)
    {
        doorBlocker.enabled = false;
        Debug.Log("Door blocker disabled.");
    }
    else
    {
        Debug.LogError("DOOR BLOCKER IS NOT ASSIGNED!");
    }

    if (passageTrigger != null)
    {
        passageTrigger.gameObject.SetActive(true);
        passageTrigger.enabled = true;
    }

    if (closedDoor != null)
        closedDoor.SetActive(false);
    else
        Debug.LogWarning("Closed door model is not assigned.");

    if (openDoor != null)
        openDoor.SetActive(true);
    else
        Debug.LogWarning("Open door model is not assigned.");

    Debug.Log(
        "DOOR STATUS | Unlocked: " + unlocked +
        " | Open Model Active: " +
        (openDoor != null && openDoor.activeSelf)
    );
}


    private void OnTriggerEnter(Collider other)
    {
        if (!unlocked)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerPassedThrough(other);
    }

    public void PlayerPassedThrough(Collider other)
    {
        if (!unlocked)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (manager != null)
        {
            Debug.Log("Player entering Room " + (roomNumber + 1));
            manager.EnterNextRoom(roomNumber);
        }
        else
        {
            Debug.LogError("RoomDoor: LabLoopManager is not assigned!");
        }
    }
}
