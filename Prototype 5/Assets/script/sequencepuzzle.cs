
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

    private string GetPath(Transform current)
    {
        string path = current.name;

        while (current.parent != null)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }

        return path;
    }

    private void Awake()
    {
        Debug.Log(
            "PUZZLE INSTANCE: " + gameObject.name +
            " | ID: " + GetInstanceID() +
            " | Orange: " + (orangeLight != null) +
            " | Purple: " + (purpleLight != null) +
            " | Blue: " + (blueLight != null) +
            " | Green: " + (greenLight != null)
        );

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

                Debug.LogWarning(
                    "MISSING LIGHT REFERENCE!" +
                    " | Object: " + gameObject.name +
                    " | Path: " + GetPath(transform) +
                    " | Room: " + roomNumber +
                    " | Light Index: " + i +
                    " | Instance ID: " + GetInstanceID(),
                    gameObject
                );

                Debug.Log(
                    "MISSING LIGHT SCRIPT LOCATION: " +
                    GetPath(transform)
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

        Debug.Log(
            "Generating Room " + roomNumber +
            " | Sequence Length: " + sequenceLength
        );
        for (int i = 0; i < sequenceLength; i++)
    {
         sequence.Add(Random.Range(0, 4));
    }

    Debug.Log(
    "ROOM " + roomNumber +
    " EXPECTED SEQUENCE: " +
    string.Join(", ", sequence)
);

        // Debug.Log(
        //     "Room " + roomNumber +
        //     " generated " + sequence.Count + " lights."
        // );

        TurnAllLightsOff();
    }

    public void StartPuzzle()
    {
        if (solved)
        {
            Debug.Log("Room " + roomNumber + " is already solved.");
            return;
        }

        Debug.Log("Starting light sequence for Room " + roomNumber);

        if (!lightsConfigured)
        {
            Debug.LogError(
                "Room " + roomNumber +
                " cannot start because its light references are missing!"
            );
            return;
        }

        if (sequenceCoroutine != null)
        {
            StopCoroutine(sequenceCoroutine);
            sequenceCoroutine = null;
        }

        if (sequence.Count == 0)
        {
            Debug.LogError(
                "Room " + roomNumber +
                " has no generated sequence!"
            );
            return;
        }

        solved = false;
        acceptingInput = false;
        playerProgress = 0;

        TurnAllLightsOff();

        sequenceCoroutine = StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        acceptingInput = false;
        playerProgress = 0;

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
            "Room " + roomNumber +
            ": Enter the sequence!"
        );
    }

    
public void ButtonPressed(int colourIndex)
{
    if (!acceptingInput || solved)
    {
        Debug.Log(
            "INPUT IGNORED | Room: " + roomNumber +
            " | Accepting: " + acceptingInput +
            " | Solved: " + solved
        );
        return;
    }

    if (colourIndex < 0 || colourIndex >= 4)
        return;

    if (playerProgress >= sequence.Count)
        return;

    int expectedColour = sequence[playerProgress];

    Debug.Log(
        "ROOM: " + roomNumber +
        " | PRESSED: " + colourIndex +
        " | EXPECTED: " + expectedColour +
        " | PROGRESS: " + playerProgress
    );

    if (expectedColour == colourIndex)
    {
        playerProgress++;

        Debug.Log(
            "CORRECT INPUT! Progress: " +
            playerProgress + "/" + sequence.Count
        );

        if (playerProgress >= sequence.Count)
        {
            solved = true;
            acceptingInput = false;

            Debug.Log("PUZZLE COMPLETED: Room " + roomNumber);

            successCoroutine = StartCoroutine(ShowSuccess());

            if (manager != null)
            {
                Debug.Log("PUZZLE MANAGER: " + manager.name);
                Debug.Log("COMPLETED ROOM: " + roomNumber);

                manager.PuzzleSolved(roomNumber);
            }
            else
            {
                Debug.LogError("Puzzle Manager is missing!");
            }
        }
    }
    else
    {
        acceptingInput = false;

        Debug.LogError(
            "WRONG BUTTON! Expected: " +
            expectedColour +
            " | Received: " + colourIndex
        );

        if (manager != null)
        {
            manager.PuzzleFailed();
        }
        else
        {
            Debug.LogError("Puzzle Manager is missing!");
        }
    }
}

    private IEnumerator ShowSuccess()
    {
        Debug.Log("Showing success animation for Room " + roomNumber);

        for (int i = 0; i < successFlashCount; i++)
        {
            for (int j = 0; j < lights.Length; j++)
            {
                if (lights[j] != null)
                {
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
            }

            yield return new WaitForSeconds(successFlashDuration);

            TurnAllLightsOff();

            yield return new WaitForSeconds(successFlashDuration);
        }

        successCoroutine = null;

        Debug.Log(
            "Success animation finished for Room " + roomNumber
        );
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
