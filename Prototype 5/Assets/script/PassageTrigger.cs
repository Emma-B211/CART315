
using UnityEngine;

public class PassageTrigger : MonoBehaviour
{
    public RoomDoor roomDoor;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("PASSAGE TRIGGER ACTIVATED: " + other.name);

        if (roomDoor != null)
        {
            roomDoor.PlayerPassedThrough(other);
        }
        else
        {
            Debug.LogError("ROOM DOOR REFERENCE IS MISSING!");
        }
    }
}
