
using UnityEngine;
using TMPro;

public class LabLoopManager : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public CharacterController characterController;

    [Header("Room Positions")]
    public Transform[] roomStartPositions;

    [Header("Puzzles")]
    public sequencepuzzle[] puzzles;

    [Header("Doors")]
    public RoomDoor[] doors;

    [Header("UI")]
    public TMP_Text messageText;

    private int currentRoom = 1;
    private bool resetting = false;
    private bool changingRoom = false;

    private void Start()
    {
        currentRoom = 1;

        Debug.Log("Experiment started. Loading Room 1.");

        if (puzzles == null || puzzles.Length == 0)
        {
            Debug.LogError("No puzzles assigned!");
            return;
        }

        if (puzzles[0] == null)
        {
            Debug.LogError("Room 1 puzzle is missing!");
            return;
        }

        // Lock all doors at the beginning.
        foreach (RoomDoor door in doors)
        {
            if (door != null)
                door.LockDoor();
        }

        // Generate sequences for all rooms.
        for (int i = 0; i < puzzles.Length; i++)
        {
            if (puzzles[i] != null)
                puzzles[i].GenerateSequence();
        }

        // Only start Room 1.
        puzzles[0].StartPuzzle();

        if (messageText != null)
            messageText.text = "Room 1: Observe the colour sequence.";
    }

    public void PuzzleSolved(int roomNumber)
    {
        Debug.Log("Puzzle solved in Room " + roomNumber);

        int index = roomNumber - 1;

        if (index < 0 || index >= doors.Length)
        {
            Debug.LogError("Door index is invalid for Room " + roomNumber);
            return;
        }

        if (doors[index] == null)
        {
            Debug.LogError("Room " + roomNumber + " door is missing!");
            return;
        }

        doors[index].UnlockDoor();

        if (messageText != null)
            messageText.text = "Correct! Door unlocked. Proceed to the next room.";
    }

    public void PuzzleFailed()
    {
        if (resetting)
            return;

        Debug.Log("Incorrect sequence! Resetting experiment.");

        ResetExperiment();
    }

    public void EnterNextRoom(int completedRoom)
    {
        if (resetting || changingRoom)
            return;

        if (completedRoom != currentRoom)
        {
            Debug.LogWarning("Unexpected door entered. Current room: " +
                             currentRoom + ", Door: " + completedRoom);
            return;
        }

        int nextRoom = completedRoom + 1;

        // Only allow progression if the current room's door is unlocked.
        int doorIndex = completedRoom - 1;

        if (doorIndex < 0 || doorIndex >= doors.Length ||
            doors[doorIndex] == null || !doors[doorIndex].IsUnlocked())
        {
            Debug.LogWarning("Door is not unlocked!");
            return;
        }

        changingRoom = true;

        if (nextRoom > puzzles.Length)
        {
            Debug.Log("All rooms completed! Restarting experiment.");
            changingRoom = false;
            ResetExperiment();
            return;
        }

        if (puzzles[nextRoom - 1] == null)
        {
            Debug.LogError("Puzzle for Room " + nextRoom + " is missing!");
            changingRoom = false;
            return;
        }

        Debug.Log("Entering Room " + nextRoom);

        currentRoom = nextRoom;

        MovePlayerToRoom(nextRoom);

        puzzles[nextRoom - 1].StartPuzzle();

        if (messageText != null)
            messageText.text = "Room " + nextRoom + ": Observe the colour sequence.";

        changingRoom = false;
    }

    public void ResetExperiment()
    {
        if (resetting)
            return;

        resetting = true;
        changingRoom = false;

        Debug.Log("RESET EXPERIMENT!");

        currentRoom = 1;

        // Lock all doors.
        foreach (RoomDoor door in doors)
        {
            if (door != null)
                door.LockDoor();
        }

        // Generate new sequences.
        foreach (sequencepuzzle puzzle in puzzles)
        {
            if (puzzle != null)
            {
                puzzle.StopAllCoroutines();
                puzzle.GenerateSequence();
            }
        }

        // Return to Room 1.
        MovePlayerToRoom(1);

        // Start only Room 1.
        if (puzzles.Length > 0 && puzzles[0] != null)
            puzzles[0].StartPuzzle();

        if (messageText != null)
            messageText.text = "Experiment restarted. Room 1.";

        resetting = false;
    }

    private void MovePlayerToRoom(int roomNumber)
    {
        int index = roomNumber - 1;

        if (player == null)
        {
            Debug.LogError("Player reference is missing!");
            return;
        }

        if (index < 0 || index >= roomStartPositions.Length ||
            roomStartPositions[index] == null)
        {
            Debug.LogError("Start position missing for Room " + roomNumber);
            return;
        }

        if (characterController != null)
            characterController.enabled = false;

        player.position = roomStartPositions[index].position;
        player.rotation = roomStartPositions[index].rotation;

        if (characterController != null)
            characterController.enabled = true;
    }
}
