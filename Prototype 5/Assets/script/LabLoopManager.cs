
using UnityEngine;
using TMPro;

public class LabLoopManager : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public CharacterController characterController;

    [Header("Room Start Positions")]
    public Transform[] roomStartPositions = new Transform[4];

    [Header("Puzzles")]
    public sequencepuzzle[] puzzles = new sequencepuzzle[4];

    [Header("Doors")]
    public RoomDoor[] doors = new RoomDoor[4];

    [Header("UI")]
    public TMP_Text messageText;

    private int currentRoom = 1;
    private bool resetting = false;
    private bool changingRoom = false;

    private void Start()
    {
        if (!ValidateSetup())
            return;

        for (int i = 0; i < 4; i++)
        {
            puzzles[i].manager = this;
            puzzles[i].roomNumber = i + 1;
            puzzles[i].sequenceLength = i + 3;

            doors[i].manager = this;
            doors[i].roomNumber = i + 1;

            doors[i].LockDoor();

            puzzles[i].GenerateSequence();
        }

        currentRoom = 1;

        MovePlayerToRoom(1);
        puzzles[0].StartPuzzle();

        UpdateMessage("Room 1: Repeat the light sequence.");
    }

    private bool ValidateSetup()
    {
        if (player == null || characterController == null)
        {
            Debug.LogError("LabLoopManager: Player or Character Controller is missing!");
            return false;
        }

        if (roomStartPositions == null || roomStartPositions.Length != 4)
        {
            Debug.LogError("Room Start Positions must have exactly 4 elements.");
            return false;
        }

        if (puzzles == null || puzzles.Length != 4)
        {
            Debug.LogError("Puzzles array must have exactly 4 elements.");
            return false;
        }

        if (doors == null || doors.Length != 4)
        {
            Debug.LogError("Doors array must have exactly 4 elements.");
            return false;
        }

        for (int i = 0; i < 4; i++)
        {
            if (roomStartPositions[i] == null ||
                puzzles[i] == null ||
                doors[i] == null)
            {
                Debug.LogError("LabLoopManager: Room " + (i + 1) +
                               " has a missing assignment.");
                return false;
            }
        }

        return true;
    }

    public void PuzzleSolved(int roomNumber)
    {
        if (resetting || roomNumber != currentRoom)
            return;

        doors[roomNumber - 1].UnlockDoor();

        UpdateMessage("Room " + roomNumber +
                      " completed! Proceed through the door.");
    }

    public void PuzzleFailed()
    {
        if (resetting || changingRoom)
            return;

        ResetExperiment(false);
    }

    public void EnterNextRoom(int completedRoom)
    {
        if (resetting || changingRoom)
            return;

        if (completedRoom != currentRoom)
            return;

        if (!doors[completedRoom - 1].IsUnlocked())
            return;

        changingRoom = true;

        if (currentRoom == 4)
        {
            ResetExperiment(true);
            changingRoom = false;
            return;
        }

        currentRoom++;

        MovePlayerToRoom(currentRoom);
        puzzles[currentRoom - 1].StartPuzzle();

        UpdateMessage("Room " + currentRoom +
                      ": Repeat the light sequence.");

        changingRoom = false;
    }

    public void ResetExperiment(bool playerWon)
    {
        if (resetting)
            return;

        resetting = true;
        currentRoom = 1;

        for (int i = 0; i < 4; i++)
        {
            doors[i].LockDoor();
            puzzles[i].ResetPuzzle();
            puzzles[i].GenerateSequence();
        }

        MovePlayerToRoom(1);
        puzzles[0].StartPuzzle();

        if (playerWon)
        {
            UpdateMessage("You won! A new experiment is beginning.");
            Debug.Log("Player completed all four rooms!");
        }
        else
        {
            UpdateMessage("Incorrect sequence! Returning to Room 1.");
            Debug.Log("Experiment failed. Restarting.");
        }

        resetting = false;
    }

    private void MovePlayerToRoom(int roomNumber)
    {
        int index = roomNumber - 1;

        if (index < 0 || index >= 4)
            return;

        characterController.enabled = false;
        player.position = roomStartPositions[index].position;
        characterController.enabled = true;
    }

    private void UpdateMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
}
