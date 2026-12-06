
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

    [Header("Puzzles")]
    public sequencepuzzle[] puzzles = new sequencepuzzle[TOTAL_ROOMS];

    [Header("Doors")]
    public RoomDoor[] doors = new RoomDoor[TOTAL_ROOMS];

    [Header("UI")]
    public TMP_Text messageText;

    private int currentRoom = 1;
    private bool resetting = false;
    private bool changingRoom = false;

    private void Awake()
    {
        Debug.Log("LAB LOOP MANAGER AWAKE");
    }

    private void Start()
    {
        Debug.Log("1. LAB LOOP MANAGER STARTED");

        if (!ValidateSetup())
        {
            Debug.LogError("2. MANAGER SETUP FAILED!");
            return;
        }

        Debug.Log("3. MANAGER SETUP PASSED!");

        // Initialize all four rooms
        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            puzzles[i].manager = this;
            puzzles[i].roomNumber = i + 1;

            // Progressive difficulty: 2, 3, 4, 5 lights
            puzzles[i].sequenceLength = 2 + i;

            doors[i].manager = this;
            doors[i].roomNumber = i + 1;
            doors[i].LockDoor();

            puzzles[i].GenerateSequence();

            Debug.Log(
                "Room " + (i + 1) +
                " initialized with " +
                puzzles[i].sequenceLength +
                " lights."
            );
        }

        currentRoom = 1;

        MovePlayerToRoom(1);

        Debug.Log("4. STARTING ROOM 1 PUZZLE!");

        puzzles[0].StartPuzzle();

        UpdateMessage("Room 1: Watch the light sequence.");

        Debug.Log("5. ROOM 1 STARTPUZZLE CALLED!");
    }

    private bool ValidateSetup()
    {
        Debug.Log(
            "RUNNING MANAGER: " + gameObject.name +
            " | ID: " + GetInstanceID() +
            " | Array is null: " + (roomStartPositions == null) +
            " | Array length: " +
            (roomStartPositions == null ? -1 : roomStartPositions.Length)
        );

        if (player == null || characterController == null)
        {
            Debug.LogError(
                "LabLoopManager: Player or Character Controller is missing!"
            );
            return false;
        }

        if (roomStartPositions == null ||
            roomStartPositions.Length != TOTAL_ROOMS)
        {
            Debug.LogError(
                "Room Start Positions must have exactly 4 elements."
            );
            return false;
        }

        if (puzzles == null || puzzles.Length != TOTAL_ROOMS)
        {
            Debug.LogError(
                "Puzzles array must have exactly 4 elements."
            );
            return false;
        }

        if (doors == null || doors.Length != TOTAL_ROOMS)
        {
            Debug.LogError(
                "Doors array must have exactly 4 elements."
            );
            return false;
        }

        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            if (roomStartPositions[i] == null ||
                puzzles[i] == null ||
                doors[i] == null)
            {
                Debug.LogError(
                    "LabLoopManager: Room " + (i + 1) +
                    " has a missing assignment."
                );

                return false;
            }
        }

        return true;
    }

   public void PuzzleSolved(int roomNumber)
{
    int index = roomNumber - 1;

    Debug.Log("========== PUZZLE SOLVED ==========");
    Debug.Log("Room Number: " + roomNumber);
    Debug.Log("Door Array Index: " + index);

    if (index < 0 || index >= doors.Length)
    {
        Debug.LogError("INVALID ROOM NUMBER: " + roomNumber);
        return;
    }

    if (doors[index] == null)
    {
        Debug.LogError("DOOR REFERENCE IS MISSING FOR ROOM " + roomNumber);
        return;
    }

    Debug.Log("DOOR OBJECT: " + doors[index].gameObject.name);
    Debug.Log("DOOR ROOM NUMBER: " + doors[index].roomNumber);

    doors[index].UnlockDoor();

    Debug.Log("DOOR UNLOCKED: " + doors[index].IsUnlocked);
    Debug.Log("==================================");
}

    public void PuzzleFailed()
{
    if (resetting || changingRoom)
        return;

    Debug.LogError(
        "PUZZLE FAILURE! Current Room: " + currentRoom
    );

    ResetExperiment(false);
}

    public void EnterNextRoom(int completedRoom)
    {
        if (resetting || changingRoom)
            return;

        if (completedRoom != currentRoom)
            return;

        if (completedRoom < 1 || completedRoom > TOTAL_ROOMS)
            return;

        if (!doors[completedRoom - 1].IsUnlocked)
            return;

        changingRoom = true;

        // Check if the player completed the final room
        if (completedRoom == TOTAL_ROOMS)
        {
            ResetExperiment(true);
            changingRoom = false;
            return;
        }

        // Move to the next room exactly once
        currentRoom++;

        MovePlayerToRoom(currentRoom);

        UpdateMessage(
            "Room " + currentRoom +
            ": Watch the light sequence."
        );

        Debug.Log("Starting Room " + currentRoom + " puzzle.");

        // Start the next room's puzzle
        puzzles[currentRoom - 1].StartPuzzle();

        changingRoom = false;
    }

    public void ResetExperiment(bool playerWon)
    {
        if (resetting)
            return;

        resetting = true;
        currentRoom = 1;

        Debug.Log("Resetting experiment...");

        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            doors[i].LockDoor();

            puzzles[i].ResetPuzzle();
            puzzles[i].GenerateSequence();
        }

        MovePlayerToRoom(1);

        puzzles[0].StartPuzzle();

        if (playerWon)
        {
            UpdateMessage(
                "You won! A new experiment is beginning."
            );

            Debug.Log("Player completed all four rooms!");
        }
        else
        {
            UpdateMessage(
                "Incorrect sequence! Returning to Room 1."
            );

            Debug.Log("Experiment failed. Restarting.");
        }

        resetting = false;
    }

    private void MovePlayerToRoom(int roomNumber)
    {
        int index = roomNumber - 1;

        if (index < 0 || index >= TOTAL_ROOMS)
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
