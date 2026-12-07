
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class sequencepuzzle : MonoBehaviour
{
    [Header("Room Settings")]
    public int roomNumber = 1;
    public int sequenceLength = 3;

    [Header("Puzzle Manager")]
    public LabLoopManager manager;

    [Header("Room Buttons")]
    public PuzzleButton[] buttons = new PuzzleButton[4];

    [Header("Individual Lights")]
    public Renderer orangeLight;
    public Renderer purpleLight;
    public Renderer blueLight;
    public Renderer greenLight;

    [Header("Light Colours")]
    public Color orangeColor = new Color(1f, 0.35f, 0.05f);
    public Color purpleColor = new Color(0.6f, 0.1f, 1f);
    public Color blueColor = new Color(0.1f, 0.5f, 1f);
    public Color greenColor = new Color(0.1f, 1f, 0.2f);

    [Header("Puzzle Feedback")]
    public Color successColor = Color.green;
    public float successFlashDuration = 0.2f;
    public int successFlashCount = 3;

    [Header("Light Timing")]
    public float lightOnDuration = 0.45f;
    public float pauseBetweenLights = 0.15f;
    public float pauseBeforePlayerInput = 0.3f;
    public float emissionStrength = 3f;

    private Renderer[] lights;
    private Color[] lightColors;
    private List<int> sequence = new List<int>();

    private int playerProgress = 0;

    private bool acceptingInput = false;
    private bool solved = false;
    private bool lightsConfigured = false;

    private Coroutine sequenceCoroutine;
    private Coroutine successCoroutine;

    private void Awake()
    {
        lights = new Renderer[]
        {
            orangeLight,
            purpleLight,
            blueLight,
            greenLight
        };

        lightColors = new Color[]
        {
            orangeColor,
            purpleColor,
            blueColor,
            greenColor
        };

        lightsConfigured = true;

        foreach (Renderer lightRenderer in lights)
        {
            if (lightRenderer == null)
                lightsConfigured = false;
        }

        RestoreNormalLightColors();
    }

    // Restore the four normal panel colours.
    private void RestoreNormalLightColors()
    {
        if (lights == null || lightColors == null)
            return;

        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] == null)
                continue;

            Material mat = lights[i].material;

            // Restore the normal colour.
            mat.color = lightColors[i];

            // Remove the green success emission.
            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }
        }
    }

    public void ConfigurePuzzle(
        LabLoopManager assignedManager,
        int assignedRoom,
        int assignedSequenceLength)
    {
        manager = assignedManager;
        roomNumber = assignedRoom;
        sequenceLength = assignedSequenceLength;

        if (buttons == null || buttons.Length != 4)
        {
            Debug.LogError(
                "Room " + roomNumber +
                " must have exactly four buttons!"
            );
            return;
        }

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null)
            {
                Debug.LogError(
                    "Room " + roomNumber +
                    " is missing button " + i
                );
                return;
            }

            if (buttons[i].colourIndex != i)
            {
                Debug.LogError(
                    "Incorrect colour index on " +
                    buttons[i].name +
                    " in Room " + roomNumber
                );
                return;
            }

            Debug.Log(
                "ASSIGNING BUTTON: " + buttons[i].name +
                " | TO PUZZLE ROOM: " + roomNumber
            );

            buttons[i].AssignPuzzle(this);
        }

        Debug.Log(
            "ROOM " + roomNumber +
            " CONNECTED! Sequence Length: " + sequenceLength
        );
    }

    public void GenerateSequence()
    {
        sequence.Clear();

        playerProgress = 0;
        solved = false;
        acceptingInput = false;

        for (int i = 0; i < sequenceLength; i++)
        {
            sequence.Add(Random.Range(0, 4));
        }

        RestoreNormalLightColors();
    }

    
public void StartPuzzle()
{
    Debug.Log(
        "START REQUEST | Room: " + roomNumber +
        " | Sequence Count: " + sequence.Count +
        " | Lights Configured: " + lightsConfigured
    );

    if (!lightsConfigured)
    {
        Debug.LogError(
            "ROOM " + roomNumber + " HAS MISSING LIGHT REFERENCES!"
        );
        return;
    }

    // Generate a sequence if one doesn't exist.
    if (sequence.Count == 0)
    {
        Debug.Log("Generating sequence for Room " + roomNumber);
        GenerateSequence();
    }

    if (sequenceCoroutine != null)
    {
        StopCoroutine(sequenceCoroutine);
        sequenceCoroutine = null;
    }

    solved = false;
    acceptingInput = false;
    playerProgress = 0;

    foreach (PuzzleButton button in buttons)
    {
        if (button != null)
            button.SetInteractable(true);
    }

    TurnAllLightsOff();

    sequenceCoroutine = StartCoroutine(PlaySequence());

    Debug.Log("ROOM " + roomNumber + ": LIGHT SEQUENCE STARTED!");
}


    private IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(pauseBeforePlayerInput);

        foreach (int colourIndex in sequence)
        {
            SetLight(colourIndex, true);

            yield return new WaitForSeconds(lightOnDuration);

            SetLight(colourIndex, false);

            yield return new WaitForSeconds(pauseBetweenLights);
        }

       yield return new WaitForSeconds(pauseBeforePlayerInput);

acceptingInput = true;
sequenceCoroutine = null;

Debug.Log(
    "ROOM " + roomNumber +
    ": SEQUENCE FINISHED - PLAYER INPUT ENABLED!"
);
    }

    public void ButtonPressed(int colourIndex)
    {
        Debug.Log(
            "BUTTON PRESSED | Puzzle Room: " + roomNumber +
            " | Manager Room: " +
            (manager != null ? manager.CurrentRoom.ToString() : "MISSING") +
            " | Accepting Input: " + acceptingInput +
            " | Solved: " + solved
        );

        if (!acceptingInput || solved)
        {
            Debug.LogWarning("INPUT BLOCKED: Puzzle is not accepting input.");
            return;
        }

        if (manager == null)
        {
            Debug.LogError("INPUT BLOCKED: LabLoopManager is missing!");
            return;
        }

        if (manager.CurrentRoom != roomNumber)
        {
            Debug.LogError(
                "ROOM MISMATCH: Puzzle is Room " + roomNumber +
                " but Manager is on Room " + manager.CurrentRoom
            );
            return;
        }

        if (colourIndex < 0 || colourIndex >= 4)
        {
            Debug.LogError("Invalid button colour index: " + colourIndex);
            return;
        }

        if (playerProgress >= sequence.Count)
        {
            Debug.LogError("Player progress exceeds sequence length.");
            return;
        }

        int expectedColour = sequence[playerProgress];

        Debug.Log(
            "EXPECTED: " + expectedColour +
            " | RECEIVED: " + colourIndex
        );

        if (expectedColour != colourIndex)
        {
            Debug.LogError("WRONG BUTTON! Resetting experiment.");
            acceptingInput = false;
            manager.PuzzleFailed();
            return;
        }

        playerProgress++;

        Debug.Log(
            "CORRECT BUTTON! Progress: " +
            playerProgress + "/" + sequence.Count
        );

        if (playerProgress >= sequence.Count)
        {
            Debug.Log("FINAL BUTTON CORRECT! Completing puzzle.");
            CompletePuzzle();
        }
    }

    private void CompletePuzzle()
    {
        if (solved)
            return;

        solved = true;
        acceptingInput = false;

        Debug.Log("PUZZLE SOLVED! ROOM " + roomNumber);

        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        foreach (PuzzleButton button in buttons)
        {
            if (button != null)
                button.SetInteractable(false);
        }

        // Turn all four lights green.
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] == null)
                continue;

            Material mat = lights[i].material;
            mat.color = successColor;

            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor(
                    "_EmissionColor",
                    successColor * emissionStrength
                );
            }
        }

        Debug.Log("SUCCESS LIGHTS ACTIVATED!");
        Debug.Log("ROOM " + roomNumber + " COMPLETED SUCCESSFULLY!");

        if (manager != null)
        {
            manager.PuzzleSolved(roomNumber);
        }
        else
        {
            Debug.LogError("LabLoopManager is missing!");
        }
    }

    private IEnumerator ShowSuccess()
    {
        for (int i = 0; i < successFlashCount; i++)
        {
            for (int j = 0; j < lights.Length; j++)
            {
                if (lights[j] == null)
                    continue;

                Material mat = lights[j].material;

                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");

                    mat.SetColor(
                        "_EmissionColor",
                        successColor * emissionStrength
                    );
                }
            }

            yield return new WaitForSeconds(successFlashDuration);

            TurnAllLightsOff();

            yield return new WaitForSeconds(successFlashDuration);
        }

        successCoroutine = null;
    }

    private void SetLight(int index, bool turnOn)
    {
        if (index < 0 || index >= lights.Length)
            return;

        if (lights[index] == null)
            return;

        Material material = lights[index].material;

        if (!material.HasProperty("_EmissionColor"))
            return;

        material.EnableKeyword("_EMISSION");

        material.SetColor(
            "_EmissionColor",
            turnOn
                ? lightColors[index] * emissionStrength
                : Color.black
        );
    }

    private void TurnAllLightsOff()
    {
        if (solved || lights == null)
            return;

        for (int i = 0; i < lights.Length; i++)
            SetLight(i, false);
    }

    public void ResetPuzzle()
    {
        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        if (successCoroutine != null)
        {
            StopCoroutine(successCoroutine);
            successCoroutine = null;
        }

        sequence.Clear();

        playerProgress = 0;
        acceptingInput = false;
        solved = false;

        // Restore original orange, purple, blue and green colours.
        RestoreNormalLightColors();

        // Re-enable all buttons.
        foreach (PuzzleButton button in buttons)
        {
            if (button != null)
                button.SetInteractable(true);
        }

        Debug.Log("ROOM " + roomNumber + ": Puzzle reset. Light colours restored.");
    }
}
