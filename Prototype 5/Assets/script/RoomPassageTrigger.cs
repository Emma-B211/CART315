
using UnityEngine;

public class RoomPassageTrigger : MonoBehaviour
{
    private RoomDoor roomDoor;

    private void Awake()
    {
        roomDoor = GetComponentInParent<RoomDoor>();

        if (roomDoor == null)
        {
            Debug.LogError(
                "RoomPassageTrigger: Cannot find RoomDoor in parent!"
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (roomDoor == null)
            return;

        roomDoor.PlayerPassedThrough();
    }
}
