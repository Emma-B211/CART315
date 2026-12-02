
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SequencePuzzle : MonoBehaviour
{
    [Header("Puzzle Buttons")]
    public PuzzleButton[] buttons;

    [Header("Difficulty")]
    public int startingLength = 2;
    public float startingSpeed = 0.8f;

    private List<int> sequence = new List<int>();

    private int playerInput = 0;
    private float flashSpeed;

    private bool acceptingInput = false;

    void Start()
    {
        SetDifficulty(0);
        ResetPuzzle();
    }

    public void SetDifficulty(int room)
    {
        int sequenceLength = startingLength + room * 2;

        flashSpeed = Mathf.Max(
            0.2f,
            startingSpeed - room * 0.12f
        );

        sequence.Clear();

        for (int i = 0; i < sequenceLength; i++)
        {
            sequence.Add(Random.Range(0, buttons.Length));
        }
    }

    public void ResetPuzzle()
    {
        StopAllCoroutines();

        acceptingInput = false;
        playerInput = 0;

        foreach (PuzzleButton button in buttons)
        {
            button.SetInteractable(false);
            button.ResetVisual();
        }

        GenerateSequence();
        StartCoroutine(ShowSequence());
    }

    void GenerateSequence()
    {
        // Generate a new sequence for the current attempt.
        int length = sequence.Count;

        sequence.Clear();

        for (int i = 0; i < length; i++)
        {
            sequence.Add(Random.Range(0, buttons.Length));
        }
    }

    IEnumerator ShowSequence()
    {
        acceptingInput = false;

        yield return new WaitForSeconds(1f);

        foreach (int index in sequence)
        {
            buttons[index].Flash();

            yield return new WaitForSeconds(flashSpeed);

            buttons[index].ResetVisual();

            yield return new WaitForSeconds(0.2f);
        }

        acceptingInput = true;

        foreach (PuzzleButton button in buttons)
        {
            button.SetInteractable(true);
        }

        Debug.Log("Repeat the sequence!");
    }

    public void ButtonPressed(int buttonIndex)
    {
        if (!acceptingInput) return;

        if (sequence[playerInput] == buttonIndex)
        {
            playerInput++;

            if (playerInput >= sequence.Count)
            {
                acceptingInput = false;

                foreach (PuzzleButton button in buttons)
                    button.SetInteractable(false);

                FindFirstObjectByType<LabLoopManager>()
                    .PuzzleSolved();
            }
        }
        else
        {
            acceptingInput = false;

            foreach (PuzzleButton button in buttons)
                button.SetInteractable(false);

            FindFirstObjectByType<LabLoopManager>()
                .PuzzleFailed();
        }
    }
}
