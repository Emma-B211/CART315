
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class sequencepuzzle : MonoBehaviour
{
    [Header("Puzzle Buttons")]
    [SerializeField] private PuzzleLightButton[] buttons;

    [Header("Door References")]
    public PuzzleDoor[] doors;

    [Header("Difficulty Settings")]
    public int startingLength = 2;
    public float startingSpeed = 0.8f;

    private List<int> sequence = new List<int>();

    private int playerInput = 0;
    private int currentDoor = 0;

    private float flashSpeed;
    private bool acceptingInput = false;
    private bool completed = false;

    private void Awake()
    {
        buttons = GetComponentsInChildren<PuzzleLightButton>();
    }

    void Start()
    {
        StartDoorPuzzle(0);
    }

    public void StartDoorPuzzle(int doorNumber)
    {
        currentDoor = doorNumber;
        completed = false;

        SetDifficulty(doorNumber);
        ResetPuzzle();
    }

    public void SetDifficulty(int doorNumber)
    {
        int sequenceLength = startingLength + doorNumber * 2;

        flashSpeed = Mathf.Max(
            0.2f,
            startingSpeed - doorNumber * 0.12f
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

        foreach (PuzzleLightButton button in buttons)
        {
            button.SetInteractable(false);
            button.ResetVisual();
        }

        GenerateSequence();

        StartCoroutine(ShowSequence());
    }

    void GenerateSequence()
    {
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

        foreach (PuzzleLightButton button in buttons)
        {
            button.SetInteractable(true);
        }
    }

    public void ButtonPressed(int buttonIndex)
    {
        if (!acceptingInput || completed)
            return;

        if (sequence[playerInput] == buttonIndex)
        {
            playerInput++;

            if (playerInput >= sequence.Count)
            {
                acceptingInput = false;
                completed = true;

                foreach (PuzzleLightButton button in buttons)
                    button.SetInteractable(false);

               doors[currentDoor].UnlockDoor();

            FindFirstObjectByType<RoomProgression>()
                .CompleteRoom();

                Debug.Log("Door " + (currentDoor + 1) + " unlocked!");
            }
        }
        else
        {
            acceptingInput = false;

            foreach (PuzzleLightButton button in buttons)
                button.SetInteractable(false);

            FindFirstObjectByType<LabLoopManager>()
                .PuzzleFailed();
        }
    }

    public int GetCurrentDoor()
    {
        return currentDoor;
    }
}
