
using UnityEngine;
using TMPro;
using System.Collections;

public class LabLoopManager : MonoBehaviour
{
    [Header("Player References")]
    public Transform player;
    public Transform startPosition;
    public CharacterController characterController;

    [Header("Puzzle References")]
    public sequencepuzzle puzzle;

    [Header("UI")]
    public TMP_Text messageText;

    [Header("Settings")]
    public float resetDelay = 2f;

    private int currentRoom = 0;
    private bool resetting = false;

    public int CurrentRoom => currentRoom;

    void Start()
    {
        StartRoom();
    }

    // Called when a puzzle is solved
    public void PuzzleSolved()
    {
        if (resetting) return;

        StartCoroutine(SuccessReset());
    }

    // Called when a puzzle is failed
    public void PuzzleFailed()
    {
        if (resetting) return;

        StartCoroutine(FailureReset());
    }

    IEnumerator SuccessReset()
    {
        resetting = true;

        ShowMessage("Excellent work. You are closer to freedom.");

        yield return new WaitForSeconds(resetDelay);

        // Rooms 1-3 progress normally
        if (currentRoom < 3)
        {
            currentRoom++;

            ResetPlayer();
            StartRoom();
        }
        else
        {
            // Room 4 puzzle is complete.
            // Unlock the fifth door instead of restarting here.
            ShowMessage("FINAL SEQUENCE COMPLETE. DOOR 5 UNLOCKED.");
        }

        resetting = false;
    }

    // Called when the player opens Door 5
    public void FinalDoorOpened()
    {
        if (resetting) return;

        StartCoroutine(FinalLoopReset());
    }

    IEnumerator FinalLoopReset()
    {
        resetting = true;

        ShowMessage("Congratulations. You are free!");

        yield return new WaitForSeconds(3f);

        ShowMessage("EXPERIMENT RESTARTING...");

        yield return new WaitForSeconds(resetDelay);

        currentRoom = 0;

        ResetPlayer();
        StartRoom();

        ShowMessage("Welcome back, subject. Please begin again.");

        resetting = false;
    }

    IEnumerator FailureReset()
    {
        resetting = true;

        ShowMessage("Incorrect. Returning to initial conditions.");

        yield return new WaitForSeconds(resetDelay);

        ResetPlayer();
        puzzle.ResetPuzzle();

        ShowMessage("Please try again, subject.");

        resetting = false;
    }

    void StartRoom()
{
    if (puzzle == null)
    {
        Debug.LogError("LabLoopManager: Puzzle reference is missing!", this);
        return;
    }

    puzzle.SetDifficulty(currentRoom);
    puzzle.ResetPuzzle();

    ShowMessage(
        "Room " + (currentRoom + 1) +
        ": Complete the laboratory sequence."
    );
}

    void ResetPlayer()
{
    if (player == null || startPosition == null)
    {
        Debug.LogError(
            "LabLoopManager: Player or Start Position is missing!",
            this
        );
        return;
    }

    if (characterController != null)
        characterController.enabled = false;

    player.position = startPosition.position;
    player.rotation = startPosition.rotation;

    if (characterController != null)
        characterController.enabled = true;
}
    void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;

        Debug.Log(message);
    }
}
