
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
    currentRoom = 1;

    Debug.Log("Experiment started. Loading Room 1.");

    if (puzzles == null || puzzles.Length == 0)
    {
        Debug.LogError("No puzzles assigned to LabLoopManager!");
        return;
    }

    for (int i = 0; i < puzzles.Length; i++)
    {
        if (puzzles[i] != null)
        {
            puzzles[i].StopAllCoroutines();
            puzzles[i].GenerateSequence();
        }
    }

    puzzles[0].StartPuzzle();
}

    public void PuzzleSolved(int roomNumber)
{
    Debug.Log("Puzzle solved in Room " + roomNumber);

    if (roomNumber < 1 || roomNumber > doors.Length)
    {
        Debug.LogError("Invalid room number: " + roomNumber);
        return;
    }

    doors[roomNumber - 1].UnlockDoor();

    if (messageText != null)
    {
        messageText.text = "Correct! Door unlocked.";
    }
}

    public void PuzzleFailed()
{
    Debug.Log("Incorrect sequence! Resetting experiment.");

    ResetExperiment();
}
   public void EnterNextRoom(int completedRoom)
{
    Debug.Log("Player entered door from Room " + completedRoom);

    currentRoom = completedRoom + 1;

    if (currentRoom > puzzles.Length)
    {
        Debug.Log("All five rooms completed!");
        ResetExperiment();
        return;
    }

    MovePlayerToRoom(currentRoom);

    Debug.Log("Starting Room " + currentRoom + " puzzle.");

    puzzles[currentRoom - 1].StartPuzzle();
}

    public void ResetExperiment()
    {
        if (resetting)
            return;

        resetting = true;
        Debug.LogError("RESET EXPERIMENT WAS CALLED!");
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
