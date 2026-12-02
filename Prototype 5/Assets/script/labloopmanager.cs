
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
    public SequencePuzzle puzzle;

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

    public void PuzzleSolved()
    {
        if (resetting) return;

        StartCoroutine(SuccessReset());
    }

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

        currentRoom++;

        if (currentRoom >= 5)
        {
            ShowMessage("Congratulations. You are free!");

            yield return new WaitForSeconds(3f);

            ShowMessage("EXPERIMENT RESTARTING...");

            yield return new WaitForSeconds(resetDelay);

            currentRoom = 0;
        }

        ResetPlayer();
        StartRoom();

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
        puzzle.SetDifficulty(currentRoom);
        puzzle.ResetPuzzle();

        ShowMessage(
            "Room " + (currentRoom + 1) +
            ": Complete the laboratory sequence."
        );
    }

    void ResetPlayer()
    {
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
