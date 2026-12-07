
using UnityEngine;
using TMPro;

public class LabLoopManager : MonoBehaviour
{
    private const int TOTAL_ROOMS = 3;
    private const int BUTTONS_PER_ROOM = 4;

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

    public int CurrentRoom
    {
        get { return currentRoom; }
    }

    private void Start()
    {
        if (!ValidateSetup())
            return;

        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            int roomNumber = i + 1;
            int sequenceLength = 2 + i;

            puzzles[i].ConfigurePuzzle(
                this,
                roomNumber,
                sequenceLength
            );

            doors[i].manager = this;
            doors[i].roomNumber = roomNumber;

            doors[i].LockDoor();

            puzzles[i].GenerateSequence();

            Debug.Log(
                "ROOM " + roomNumber +
                " INITIALIZED | Sequence Length: " +
                sequenceLength
            );
        }

        currentRoom = 1;

        MovePlayerToRoom(1);

        puzzles[0].StartPuzzle();

        UpdateMessage("Room 1: Watch the light sequence.");
    }

    private bool ValidateSetup()
    {
        if (player == null ||
            characterController == null ||
            roomStartPositions == null ||
            puzzles == null ||
            doors == null ||
            roomStartPositions.Length != TOTAL_ROOMS ||
            puzzles.Length != TOTAL_ROOMS ||
            doors.Length != TOTAL_ROOMS)
        {
            Debug.LogError(
                "LabLoopManager setup is incomplete. " +
                "Assign exactly three room positions, puzzles and doors."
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
                    "Missing assignment for Room " + (i + 1)
                );

                return false;
            }

            // Make sure each room has its own puzzle component.
            for (int previous = 0; previous < i; previous++)
            {
                if (puzzles[i] == puzzles[previous])
                {
                    Debug.LogError(
                        "ROOM ASSIGNMENT ERROR: Room " + (i + 1) +
                        " and Room " + (previous + 1) +
                        " reference the same sequencepuzzle component!"
                    );

                    return false;
                }

                if (doors[i] == doors[previous])
                {
                    Debug.LogError(
                        "DOOR ASSIGNMENT ERROR: Rooms " +
                        (previous + 1) + " and " + (i + 1) +
                        " reference the same door!"
                    );

                    return false;
                }
            }

            if (puzzles[i].buttons == null ||
                puzzles[i].buttons.Length != BUTTONS_PER_ROOM)
            {
                Debug.LogError(
                    "Room " + (i + 1) +
                    " must have exactly four assigned buttons."
                );

                return false;
            }

            for (int j = 0; j < BUTTONS_PER_ROOM; j++)
            {
                PuzzleButton button = puzzles[i].buttons[j];

                if (button == null)
                {
                    Debug.LogError(
                        "Room " + (i + 1) +
                        " is missing button " + j
                    );

                    return false;
                }

                if (button.colourIndex != j)
                {
                    Debug.LogError(
                        "Incorrect colour index on " +
                        button.name + " in Room " + (i + 1)
                    );

                    return false;
                }

                // Make sure no physical button belongs to two rooms.
                for (int previousRoom = 0; previousRoom <= i; previousRoom++)
                {
                    int limit = previousRoom == i ? j : BUTTONS_PER_ROOM;

                    for (int previousButton = 0;
                         previousButton < limit;
                         previousButton++)
                    {
                        if (puzzles[previousRoom].buttons[previousButton] == button)
                        {
                            Debug.LogError(
                                "BUTTON ASSIGNMENT ERROR: " +
                                button.name +
                                " is assigned to more than one room!"
                            );

                            return false;
                        }
                    }
                }
            }
        }

        Debug.Log("LAB LOOP MANAGER: All three rooms validated.");

        return true;
    }

    public void PuzzleSolved(int roomNumber)
    {
        Debug.Log(
            "PUZZLE SOLVED: LabLoopManager received Room " +
            roomNumber
        );

        int index = roomNumber - 1;

        if (index < 0 || index >= TOTAL_ROOMS)
        {
            Debug.LogError("Invalid room number: " + roomNumber);
            return;
        }

        if (roomNumber != currentRoom)
        {
            Debug.LogError(
                "ROOM MISMATCH! Solved: " + roomNumber +
                " Current: " + currentRoom
            );

            return;
        }

        if (doors[index] == null)
        {
            Debug.LogError(
                "Door reference missing for Room " + roomNumber
            );

            return;
        }

        doors[index].UnlockDoor();

        UpdateMessage(
            "PUZZLE COMPLETE!\n" +
            "Room " + roomNumber +
            " completed! The door is unlocked."
        );

        Debug.Log(
            "SUCCESS: Room " + roomNumber +
            " door unlocked!"
        );
    }

    public void PuzzleFailed()
    {
        if (resetting || changingRoom)
            return;

        Debug.LogError(
            "PUZZLE FAILED! Returning to Room 1."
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

        if (completedRoom == TOTAL_ROOMS)
        {
            ResetExperiment(true);
            changingRoom = false;
            return;
        }

        currentRoom++;

        MovePlayerToRoom(currentRoom);

        UpdateMessage(
            "Room " + currentRoom +
            ": Watch the light sequence."
        );

        puzzles[currentRoom - 1].StartPuzzle();

        changingRoom = false;
    }

    public void ResetExperiment(bool playerWon)
    {
        if (resetting)
            return;

        resetting = true;
        currentRoom = 1;

        for (int i = 0; i < TOTAL_ROOMS; i++)
        {
            doors[i].LockDoor();

            puzzles[i].ResetPuzzle();
            puzzles[i].GenerateSequence();
        }

        MovePlayerToRoom(1);

        puzzles[0].StartPuzzle();

        UpdateMessage(
            playerWon
                ? "EXPERIMENT COMPLETE!\nYou solved all three rooms!"
                : "INCORRECT SEQUENCE!\nReturning to Room 1."
        );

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
        {
            messageText.text = message;
            messageText.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "LabLoopManager: Message Text is not assigned!"
            );
        }
    }
}
