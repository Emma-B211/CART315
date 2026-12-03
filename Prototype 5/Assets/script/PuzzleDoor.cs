
using UnityEngine;
using UnityEngine.InputSystem;

public class PuzzleDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform door;

    public Vector3 openRotation;

    public float openSpeed = 2f;

    [Header("Door Information")]
    public int doorNumber = 1;

    private bool unlocked = false;
    private bool opened = false;

    private Quaternion closedRotation;
    private Quaternion targetRotation;

  void Start()
{
    if (door == null)
        door = transform;

    closedRotation = door.localRotation;
    targetRotation = closedRotation;

    unlocked = false;
    opened = false;
}
    void Update()
    {
        door.localRotation = Quaternion.Slerp(
            door.localRotation,
            targetRotation,
            Time.deltaTime * openSpeed
        );
    }

    public void UnlockDoor()
    {
        unlocked = true;

        Debug.Log("Door " + doorNumber + " unlocked!");
    }

    public void OpenDoor()
{
    if (!unlocked || opened)
        return;

    opened = true;

    targetRotation = closedRotation *
        Quaternion.Euler(openRotation);

    if (doorNumber == 5)
    {
        FindFirstObjectByType<LabLoopManager>()
            .FinalDoorOpened();
    }
}

    public bool IsUnlocked()
    {
        return unlocked;
    }
}
