
using UnityEngine;

public class RoomPassageTrigger : MonoBehaviour
{
    private RoomDoor roomDoor;

    private void Awake()
    {
        roomDoor = GetComponentInParent<RoomDoor>();

        if (roomDoor == null)
        {
            Debug.LogError("PASSAGE TRIGGER: RoomDoor not found!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (roomDoor == null)
            return;

        if (roomDoor.manager == null)
        {
            Debug.LogError("PASSAGE TRIGGER: Manager missing!");
            return;
        }

        // Find the player's CharacterController.
        CharacterController player =
            other.GetComponentInParent<CharacterController>();

        // Ignore anything that isn't the actual player.
        if (player == null ||
            player != roomDoor.manager.characterController)
            return;

        Debug.Log(
            "PLAYER ENTERED ROOM " + roomDoor.roomNumber +
            " PASSAGE!"
        );

        roomDoor.PlayerPassedThrough();
    }
}
