
using UnityEngine;

public class PassageTrigger : MonoBehaviour
{
    public RoomDoor roomDoor;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Passage trigger detected: " + other.name);

        if (roomDoor != null)
        {
            roomDoor.PlayerPassedThrough(other);
        }
        else
        {
            Debug.LogError("RoomDoor is not assigned!");
        }
    }
}
