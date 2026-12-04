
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
    public Renderer greenLight;
    public Renderer blueLight;
    public Renderer purpleLight;
    public Renderer orangeLight;

    [Header("Light Colours")]
    public Color greenColor = new Color(0.1f, 1f, 0.2f);
    public Color blueColor = new Color(0.1f, 0.6f, 1f);
    public Color purpleColor = new Color(0.7f, 0.1f, 1f);
    public Color orangeColor = new Color(1f, 0.4f, 0.05f);

    [Header("Light Settings")]
    public float lightDuration = 0.7f;
    public float lightPause = 0.3f;
    public float sequenceStartDelay = 1f;

    [Header("Glow Settings")]
    public float inactiveGlow = 0.15f;
    public float activeGlow = 3f;

    private List<int> correctSequence = new List<int>();

    private int playerProgress = 0;

    private bool acceptingInput = false;
    private bool completed = false;
    private bool playingSequence = false;

    private Renderer[] lights;
    private Color[] colours;

    private void Awake()
{
    lights = new Renderer[]
    {
        orangeLight,  // Index 0
        purpleLight,  // Index 1
        blueLight,    // Index 2
        greenLight    // Index 3
    };

    colours = new Color[]
    {
        orangeColor,  // Index 0
        purpleColor,  // Index 1
        blueColor,    // Index 2
        greenColor    // Index 3
    };

    TurnAllLightsOff();
}   
 private void Start()
    {
        // The manager controls when each room starts.
        // Only generate a sequence here if one hasn't been generated.
        if (correctSequence.Count == 0)
        {
            GenerateSequence();
        }
    }

   public void GenerateSequence()
{
    correctSequence.Clear();

    for (int i = 0; i < sequenceLength; i++)
    {
        int colour = Random.Range(0, 4);
        correctSequence.Add(colour);
    }

    string[] colourNames =
    {   "Orange",
        "Purple",
        "Light Blue",
        "Green"
        
    };

    string sequenceText = "";

    foreach (int colour in correctSequence)
    {
        sequenceText += colourNames[colour] + " ";
    }

    Debug.Log("ROOM " + roomNumber +
              " GENERATED SEQUENCE: " + sequenceText);
}

    public void StartPuzzle()
    {
        StopAllCoroutines();

        playerProgress = 0;
        completed = false;
        acceptingInput = false;
        playingSequence = false;

        TurnAllLightsOff();

        if (correctSequence.Count == 0)
        {
            GenerateSequence();
        }

        StartCoroutine(ShowSequence());
    }

    private IEnumerator ShowSequence()
    {
        playingSequence = true;
        acceptingInput = false;

        yield return new WaitForSeconds(sequenceStartDelay);

        foreach (int colour in correctSequence)
        {
            SetLight(colour, true);

            yield return new WaitForSeconds(lightDuration);

            SetLight(colour, false);

            yield return new WaitForSeconds(lightPause);
        }

        playingSequence = false;
        acceptingInput = true;

        Debug.Log("Room " + roomNumber + ": Enter the light sequence!");
    }

   public void ButtonPressed(int colourIndex)
{
    if (!acceptingInput || completed || playingSequence)
    {
        Debug.Log("Puzzle is not accepting input.");
        return;
    }

    if (colourIndex < 0 || colourIndex > 3)
        return;

    int expectedColour = correctSequence[playerProgress];

    string[] colourNames =
    {
        "Orange",
        "Purple",
        "Light Blue",
        "Green"
    };

    Debug.Log("ROOM: " + roomNumber);
    Debug.Log("EXPECTED INDEX: " + expectedColour +
              " (" + colourNames[expectedColour] + ")");
    Debug.Log("PRESSED INDEX: " + colourIndex +
              " (" + colourNames[colourIndex] + ")");

    if (colourIndex == expectedColour)
    {
        playerProgress++;

        Debug.Log("CORRECT! " + playerProgress +
                  "/" + correctSequence.Count);

        if (playerProgress >= correctSequence.Count)
        {
            PuzzleCompleted();
        }
    }
    else
    {
        Debug.LogError("WRONG COLOUR!");
        PuzzleFailed();
    }
}

    private void PuzzleCompleted()
{
    completed = true;
    acceptingInput = false;

    TurnAllLightsOff();

    Debug.Log("ROOM " + roomNumber + " PUZZLE COMPLETED!");

    if (manager != null)
    {
        manager.PuzzleSolved(roomNumber);
    }
    else
    {
        Debug.LogError("LabLoopManager is not assigned!");
    }
}

    private void PuzzleFailed()
    {
        acceptingInput = false;

        StopAllCoroutines();

        TurnAllLightsOff();

        Debug.Log("Puzzle failed! Resetting experiment.");

        if (manager != null)
        {
            manager.PuzzleFailed();
        }
    }

    private IEnumerator TurnOffPressedLight(int index)
    {
        SetLight(index, true);

        yield return new WaitForSeconds(0.2f);

        SetLight(index, false);
    }

    private void SetLight(int index, bool on)
    {
        if (index < 0 || index >= lights.Length)
            return;

        if (lights[index] == null)
            return;

        Material material = lights[index].material;

        material.EnableKeyword("_EMISSION");

        if (on)
        {
            material.SetColor(
                "_EmissionColor",
                colours[index] * activeGlow
            );
        }
        else
        {
            material.SetColor(
                "_EmissionColor",
                colours[index] * inactiveGlow
            );
        }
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
        GenerateSequence();
        StartPuzzle();
    }

    public bool IsCompleted()
    {
        return completed;
    }
}
