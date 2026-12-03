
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
            greenLight,
            blueLight,
            purpleLight,
            orangeLight
        };

        colours = new Color[]
        {
            greenColor,
            blueColor,
            purpleColor,
            orangeColor
        };

        TurnAllLightsOff();
    }

    private void Start()
    {
        GenerateSequence();
        StartPuzzle();
    }

    public void GenerateSequence()
    {
        correctSequence.Clear();

        for (int i = 0; i < sequenceLength; i++)
        {
            int colour = Random.Range(0, 4);
            correctSequence.Add(colour);
        }
    }

    public void StartPuzzle()
    {
        StopAllCoroutines();

        playerProgress = 0;
        completed = false;
        acceptingInput = false;
        playingSequence = false;

        TurnAllLightsOff();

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
    }

    public void ButtonPressed(int colourIndex)
    {
        if (!acceptingInput || completed || playingSequence)
            return;

        if (colourIndex < 0 || colourIndex > 3)
            return;

        if (colourIndex == correctSequence[playerProgress])
        {
            playerProgress++;

            if (playerProgress >= correctSequence.Count)
            {
                PuzzleCompleted();
            }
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

        TurnAllLightsOff();

        if (manager != null)
        {
            manager.PuzzleSolved(roomNumber);
        }
    }

    private void PuzzleFailed()
    {
        acceptingInput = false;

        StopAllCoroutines();

        TurnAllLightsOff();

        if (manager != null)
        {
            manager.PuzzleFailed();
        }
    }

    private void SetLight(int index, bool on)
    {
        if (index < 0 || index >= lights.Length)
            return;

        if (lights[index] == null)
            return;

        Material material = lights[index].material;

        if (on)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", colours[index] * 3f);
            material.color = colours[index];
        }
        else
        {
            material.SetColor("_EmissionColor", Color.black);
            material.color = Color.black;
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
