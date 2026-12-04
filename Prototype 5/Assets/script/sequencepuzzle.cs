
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

    private Coroutine sequenceCoroutine;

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

       for (int i = 0; i < lights.Length; i++)
{
    if (lights[i] == null)
    {
        Debug.LogWarning(
            "Missing light on Object: " + gameObject.name +
            " | Room: " + roomNumber +
            " | Light Index: " + i +
            " | Instance ID: " + GetInstanceID()
        );
    }
}

        TurnAllLightsOff();
    }

    public void GenerateSequence()
    {
        sequence.Clear();

        playerProgress = 0;
        acceptingInput = false;
        solved = false;

        for (int i = 0; i < sequenceLength; i++)
        {
            sequence.Add(Random.Range(0, 4));
        }

        TurnAllLightsOff();

        Debug.Log(
            "Room " + roomNumber +
            " generated a sequence of " + sequenceLength + " lights."
        );
    }

    public void StartPuzzle()
    {
        Debug.Log("Starting light sequence for Room " + roomNumber);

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
            return;

        if (colourIndex < 0 || colourIndex >= 4)
            return;

        if (playerProgress >= sequence.Count)
            return;

        Debug.Log(
            "Room " + roomNumber +
            ": Button pressed " + colourIndex
        );

        if (sequence[playerProgress] == colourIndex)
        {
            playerProgress++;

            if (playerProgress >= sequence.Count)
            {
                solved = true;
                acceptingInput = false;

                Debug.Log("Room " + roomNumber + " solved!");

                if (manager != null)
                    manager.PuzzleSolved(roomNumber);
                else
                    Debug.LogError("Puzzle Manager is missing!");
            }
        }
        else
        {
            acceptingInput = false;

            Debug.Log("Incorrect sequence in Room " + roomNumber);

            if (manager != null)
                manager.PuzzleFailed();
        }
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

        sequence.Clear();

        playerProgress = 0;
        acceptingInput = false;
        solved = false;

        TurnAllLightsOff();
    }
}
