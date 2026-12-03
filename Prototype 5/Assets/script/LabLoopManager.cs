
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

    private void Start()
    {
        ResetExperiment();
    }

    public void PuzzleSolved(int roomNumber)
    {
        if (roomNumber != currentRoom)
            return;

        int index = roomNumber - 1;

        if (index >= 0 && index < doors.Length)
            doors[index].UnlockDoor();

        if (messageText != null)
            messageText.text = "ROOM COMPLETED!\nDOOR UNLOCKED.";
    }

    public void PuzzleFailed()
    {
        if (resetting)
            return;

        if (messageText != null)
            messageText.text = "INCORRECT SEQUENCE!\nRESETTING EXPERIMENT...";

        ResetExperiment();
    }

    public void EnterNextRoom(int completedRoom)
    {
        if (completedRoom != currentRoom)
            return;

        if (completedRoom >= 5)
        {
            ResetExperiment();
            return;
        }

        currentRoom++;

        MovePlayerToRoom(currentRoom);

        puzzles[currentRoom - 1].StartPuzzle();

        if (messageText != null)
            messageText.text = "ROOM " + currentRoom + "\nOBSERVE THE SEQUENCE.";
    }

    public void ResetExperiment()
    {
        if (resetting)
            return;

        resetting = true;

        currentRoom = 1;

        foreach (RoomDoor door in doors)
        {
            if (door != null)
                door.LockDoor();
        }

        foreach (sequencepuzzle puzzle in puzzles)
        {
            if (puzzle != null)
                puzzle.GenerateSequence();
        }

        MovePlayerToRoom(1);

        if (puzzles.Length > 0 && puzzles[0] != null)
            puzzles[0].StartPuzzle();

        resetting = false;
    }

    private void MovePlayerToRoom(int roomNumber)
    {
        int index = roomNumber - 1;

        if (player == null ||
            index < 0 ||
            index >= roomStartPositions.Length ||
            roomStartPositions[index] == null)
            return;

        if (characterController != null)
            characterController.enabled = false;

        player.position = roomStartPositions[index].position;
        player.rotation = roomStartPositions[index].rotation;

        if (characterController != null)
            characterController.enabled = true;
    }
}
