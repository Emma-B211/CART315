
using UnityEngine;

public class RoomProgression : MonoBehaviour
{
    [Header("Puzzle Reference")]
    public sequencepuzzle puzzle;

    [Header("Room Settings")]
    public int currentRoom = 0;
    public int totalRooms = 4;

    public void CompleteRoom()
    {
        currentRoom++;

        if (currentRoom < totalRooms)
        {
            puzzle.StartDoorPuzzle(currentRoom);

            Debug.Log("Entering Room " + (currentRoom + 1));
        }
        else
        {
            Debug.Log("All rooms completed!");
        }
    }
}
