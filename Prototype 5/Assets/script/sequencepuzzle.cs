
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
    public float lightOnDuration = 0.7f;
    public float pauseBetweenLights = 0.3f;
    public float pauseBeforePlayerInput = 0.5f;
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

        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] == null)
            {
                lightsConfigured = false;
                Debug.LogError(
                    "Missing light reference at index " + i +
                    " on puzzle " + gameObject.name
                );
            }
        }

        TurnAllLightsOff();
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

        Debug.Log(
            "Room " + roomNumber +
            " generated sequence: " + string.Join(", ", sequence)
        );

        TurnAllLightsOff();
    }

    public void StartPuzzle()
    {
        Debug.Log(
    "STARTING PUZZLE | OBJECT: " + gameObject.name +
    " | ROOM NUMBER: " + roomNumber +
    " | INSTANCE ID: " + GetInstanceID()
);
        if (solved)
            return;

        if (!lightsConfigured)
        {
            Debug.LogError(
                "Room " + roomNumber + " has missing light references."
            );
            return;
        }

        if (sequence.Count == 0)
        {
            Debug.LogError(
                "Room " + roomNumber + " has no generated sequence."
            );
            return;
        }

        if (sequenceCoroutine != null)
            StopCoroutine(sequenceCoroutine);

        solved = false;
        acceptingInput = false;
        playerProgress = 0;

        TurnAllLightsOff();

        sequenceCoroutine = StartCoroutine(PlaySequence());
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

        Debug.Log("Room " + roomNumber + ": Enter the sequence!");
    }


public void ButtonPressed(int colourIndex)
{
    Debug.LogError(
        "TEST 3: INPUT RECEIVED | Room: " + roomNumber +
        " | Button Index: " + colourIndex
    );

    Debug.Log(
        "Accepting Input: " + acceptingInput +
        " | Solved: " + solved +
        " | Progress: " + playerProgress +
        " | Sequence Length: " + sequence.Count
    );

    if (!acceptingInput || solved)
    {
        Debug.LogWarning("INPUT REJECTED: Puzzle is not accepting input!");
        return;
    }

    if (colourIndex < 0 || colourIndex >= 4)
    {
        Debug.LogError("INVALID BUTTON INDEX!");
        return;
    }

    if (playerProgress >= sequence.Count)
        return;

    int expectedColour = sequence[playerProgress];

    string[] colours =
    {
        "ORANGE", "PURPLE", "BLUE", "GREEN"
    };

    Debug.Log(
        "EXPECTED: " + colours[expectedColour] +
        " | RECEIVED: " + colours[colourIndex]
    );

    if (expectedColour != colourIndex)
    {
        acceptingInput = false;

        Debug.LogError("WRONG BUTTON!");

        if (manager != null)
            manager.PuzzleFailed();

        return;
    }

    playerProgress++;

    Debug.LogError(
        "CORRECT INPUT: " + playerProgress +
        "/" + sequence.Count
    );

    if (playerProgress == sequence.Count)
    {
        Debug.LogError("ALL INPUTS CORRECT! COMPLETING PUZZLE!");
        CompletePuzzle();
    }
}


    private void CompletePuzzle()
    {
        if (solved)
            return;

        solved = true;
        acceptingInput = false;

        Debug.Log(
            "PUZZLE COMPLETED! Room " + roomNumber
        );

        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        successCoroutine = StartCoroutine(ShowSuccess());

        // Find the manager if it was not assigned.
        if (manager == null)
            manager = FindFirstObjectByType<LabLoopManager>();

        if (manager == null)
        {
            Debug.LogError(
                "CANNOT UNLOCK DOOR: No LabLoopManager found!"
            );
            return;
        }

        Debug.Log(
            "Sending unlock request to LabLoopManager for Room " +
            roomNumber
        );

        manager.PuzzleSolved(roomNumber);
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

    string[] colourNames =
    {
        "ORANGE",
        "PURPLE",
        "BLUE",
        "GREEN"
    };

    if (turnOn)
    {
        Debug.Log(
            "LIGHT FLASHING: " + colourNames[index] +
            " | INDEX: " + index +
            " | PUZZLE: " + gameObject.name
        );
    }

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
        if (lights == null)
            return;

        for (int i = 0; i < lights.Length; i++)
        {
            SetLight(i, false);
        }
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

        TurnAllLightsOff();

        Debug.Log("Room " + roomNumber + " puzzle reset.");
    }
}
