
using UnityEngine;
using TMPro;

public class LabLoopManager : MonoBehaviour
{
    private const int TOTAL_ROOMS = 4;

    [Header("Player")]
    public Transform player;
    public CharacterController characterController;

    [Header("Room Start Positions")]
    public Transform[] roomStartPositions = new Transform[TOTAL_ROOMS];

    [Header("Room Puzzles")]
    public sequencepuzzle[] puzzles = new sequencepuzzle[TOTAL_ROOMS];

    [Header("Room Doors")]
    public RoomDoor[] doors = new RoomDoor[TOTAL_ROOMS];

    [Header("UI")]
    public TMP_Text messageText;

    private int currentRoom = 1;
    private bool resetting = false;
    private bool changingRoom = false;

    private void Start()
    {
        if (!ValidateSetup())
            return;

        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            puzzles[i].manager = this;
            puzzles[i].roomNumber = i + 1;
            puzzles[i].sequenceLength = i + 3;

            doors[i].manager = this;
            doors[i].roomNumber = i + 1;

            doors[i].LockDoor();

            puzzles[i].ResetPuzzle();
            puzzles[i].GenerateSequence();
        }

        currentRoom = 1;

        MovePlayerToRoom(1);
        puzzles[0].StartPuzzle();

        UpdateMessage("Room 1: Repeat the light sequence.");
    }

    private bool ValidateSetup()
    {
        if (player == null)
        {
            Debug.LogError("LabLoopManager: Player is not assigned!");
            return false;
        }

        if (characterController == null)
        {
            Debug.LogError("LabLoopManager: Character Controller is not assigned!");
            return false;
        }

        if (roomStartPositions == null ||
            roomStartPositions.Length != TOTAL_ROOMS)
        {
            Debug.LogError("LabLoopManager: Room Start Positions must have exactly 4 elements.");
            return false;
        }

        if (puzzles == null || puzzles.Length != TOTAL_ROOMS)
        {
            Debug.LogError("LabLoopManager: Puzzles array must have exactly 4 elements.");
            return false;
        }

        if (doors == null || doors.Length != TOTAL_ROOMS)
        {
            Debug.LogError("LabLoopManager: Doors array must have exactly 4 elements.");
            return false;
        }

        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            if (roomStartPositions[i] == null)
            {
                Debug.LogError("LabLoopManager: Room " + (i + 1) +
                               " start position is missing!");
                return false;
            }

            if (puzzles[i] == null)
            {
                Debug.LogError("LabLoopManager: Room " + (i + 1) +
                               " puzzle is missing!");
                return false;
            }

            if (doors[i] == null)
            {
                Debug.LogError("LabLoopManager: Room " + (i + 1) +
                               " door is missing!");
                return false;
            }

            if (puzzles[i].lightPanelAnimator == null)
            {
                Debug.LogError("LabLoopManager: Room " + (i + 1) +
                               " LightPanelAnimator is missing!");
                return false;
            }
        }

        return true;
    }

    public void PuzzleSolved(int roomNumber)
    {
        if (resetting || roomNumber != currentRoom)
            return;

        int index = roomNumber - 1;

        if (index < 0 || index >= TOTAL_ROOMS)
            return;

        doors[index].UnlockDoor();

        UpdateMessage("Room " + roomNumber +
                      " completed! Proceed through the open door.");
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

        int index = completedRoom - 1;

        if (index < 0 || index >= TOTAL_ROOMS)
            return;

        if (!doors[index].IsUnlocked())
        {
            UpdateMessage("Complete the puzzle before leaving this room.");
            return;
        }

        changingRoom = true;

        // Completing Room 4 finishes the experiment.
        if (currentRoom == TOTAL_ROOMS)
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

        // Lock all doors and generate new sequences.
        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            doors[i].LockDoor();

            puzzles[i].ResetPuzzle();
            puzzles[i].GenerateSequence();
        }

        // Return the player to Room 1.
        MovePlayerToRoom(1);

        // Start the first puzzle again.
        puzzles[0].StartPuzzle();

        if (playerWon)
        {
            UpdateMessage("Congratulations! You completed all 4 rooms. A new experiment begins!");
            Debug.Log("PLAYER WON! All four rooms completed.");
        }
        else
        {
            UpdateMessage("Incorrect sequence! Experiment restarting at Room 1.");
            Debug.Log("Experiment failed. Returning to Room 1.");
        }

        resetting = false;
    }

    private void MovePlayerToRoom(int roomNumber)
    {
        int index = roomNumber - 1;

        if (index < 0 || index >= TOTAL_ROOMS)
        {
            Debug.LogError("LabLoopManager: Invalid room number " + roomNumber);
            return;
        }

        characterController.enabled = false;

        player.position = roomStartPositions[index].position;

        characterController.enabled = true;

        Debug.Log("Player moved to Room " + roomNumber);
    }

    private void UpdateMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
}
