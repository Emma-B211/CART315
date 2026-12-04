
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class sequencepuzzle : MonoBehaviour
{
    [Header("Room Settings")]
    public int roomNumber = 1;
    public int sequenceLength = 3;
    public LabLoopManager manager;

    [Header("Light Panel")]
    public LightPanelAnimator lightPanelAnimator;

    [Header("Sequence Timing")]
    public float lightOnDuration = 0.7f;
    public float pauseBetweenLights = 0.3f;
    public float pauseBeforePlayerInput = 0.5f;

    private List<int> correctSequence = new List<int>();
    private int playerProgress = 0;

    private bool puzzleStarted = false;
    private bool playingSequence = false;
    private bool acceptingInput = false;
    private bool completed = false;

    private Coroutine sequenceCoroutine;

    public void GenerateSequence()
    {
        correctSequence.Clear();

        for (int i = 0; i < sequenceLength; i++)
        {
            correctSequence.Add(Random.Range(0, 4));
        }

        playerProgress = 0;
        completed = false;
        puzzleStarted = false;
        acceptingInput = false;
        playingSequence = false;

        if (lightPanelAnimator != null)
            lightPanelAnimator.TurnAllOff();

        Debug.Log("Room " + roomNumber + " generated a new sequence.");
    }

    public void StartPuzzle()
    {
        if (completed || playingSequence)
            return;

        if (correctSequence.Count == 0)
            GenerateSequence();

        puzzleStarted = true;
        acceptingInput = false;
        playerProgress = 0;

        if (sequenceCoroutine != null)
            StopCoroutine(sequenceCoroutine);

        sequenceCoroutine = StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        playingSequence = true;
        acceptingInput = false;

        if (lightPanelAnimator == null)
        {
            Debug.LogError("Room " + roomNumber +
                           ": LightPanelAnimator is not assigned!");
            playingSequence = false;
            yield break;
        }

        lightPanelAnimator.TurnAllOff();

        yield return new WaitForSeconds(pauseBeforePlayerInput);

        foreach (int lightIndex in correctSequence)
        {
            lightPanelAnimator.ShowPuzzleLight(lightIndex, true);

            yield return new WaitForSeconds(lightOnDuration);

            lightPanelAnimator.ShowPuzzleLight(lightIndex, false);

            yield return new WaitForSeconds(pauseBetweenLights);
        }

        lightPanelAnimator.TurnAllOff();

        playingSequence = false;
        acceptingInput = true;
        playerProgress = 0;

        Debug.Log("Room " + roomNumber + ": Player can now enter the sequence.");
    }

    public void ButtonPressed(int colourIndex)
    {
        if (!puzzleStarted || !acceptingInput || completed)
            return;

        if (colourIndex < 0 || colourIndex > 3)
            return;

        if (playerProgress >= correctSequence.Count)
            return;

        int expectedColour = correctSequence[playerProgress];

        Debug.Log("Room " + roomNumber +
                  ": Expected " + expectedColour +
                  ", pressed " + colourIndex);

        if (colourIndex == expectedColour)
        {
            playerProgress++;

            if (playerProgress >= correctSequence.Count)
                PuzzleCompleted();
        }
        else
        {
            PuzzleFailed();
        }
    }

    private void PuzzleCompleted()
    {
        completed = true;
        acceptingInput = false;
        puzzleStarted = false;

        if (lightPanelAnimator != null)
            lightPanelAnimator.TurnAllOff();

        Debug.Log("Room " + roomNumber + " puzzle completed!");

        if (manager != null)
            manager.PuzzleSolved(roomNumber);
        else
            Debug.LogError("Room " + roomNumber + ": LabLoopManager is missing!");
    }

    private void PuzzleFailed()
    {
        acceptingInput = false;
        puzzleStarted = false;

        if (lightPanelAnimator != null)
            lightPanelAnimator.TurnAllOff();

        Debug.Log("Room " + roomNumber + ": Incorrect sequence!");

        if (manager != null)
            manager.PuzzleFailed();
        else
            Debug.LogError("Room " + roomNumber + ": LabLoopManager is missing!");
    }

    public void ResetPuzzle()
    {
        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        correctSequence.Clear();

        playerProgress = 0;
        puzzleStarted = false;
        playingSequence = false;
        acceptingInput = false;
        completed = false;

        if (lightPanelAnimator != null)
            lightPanelAnimator.TurnAllOff();
    }

    public bool IsCompleted()
    {
        return completed;
    }
}
