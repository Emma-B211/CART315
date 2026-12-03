
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PuzzleDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform door;
    public Vector3 openRotation;
    public float openSpeed = 2f;

    [Header("References")]
    public SequencePuzzle puzzle;
    public TMP_Text doorMessage;

    [Header("Interaction")]
    public float interactionDistance = 3f;
    public Camera playerCamera;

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

        ShowMessage("DOOR LOCKED - COMPLETE THE EXPERIMENT.");
    }

    void Update()
    {
        door.localRotation = Quaternion.Slerp(
            door.localRotation,
            targetRotation,
            Time.deltaTime * openSpeed
        );

        if (!unlocked || opened)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
            {
                ShowMessage("Press E to open door.");

                if (Keyboard.current != null &&
                    Keyboard.current.eKey.wasPressedThisFrame)
                {
                    OpenDoor();
                }

                return;
            }
        }

        ShowMessage("DOOR UNLOCKED");
    }

    public void UnlockDoor()
    {
        unlocked = true;
        ShowMessage("ACCESS GRANTED - DOOR UNLOCKED.");
    }

    void OpenDoor()
    {
        opened = true;

        targetRotation = closedRotation *
            Quaternion.Euler(openRotation);

        ShowMessage("DOOR OPENING...");
    }

    void ShowMessage(string message)
    {
        if (doorMessage != null)
            doorMessage.text = message;
    }

    public void LockDoor()
    {
        unlocked = false;
        opened = false;
        targetRotation = closedRotation;
    }
}
