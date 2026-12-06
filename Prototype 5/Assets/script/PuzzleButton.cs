
using UnityEngine;
using System.Collections;

public class PuzzleButton : MonoBehaviour
{
    [Header("Puzzle Reference")]
    public sequencepuzzle puzzle;

    [Header("Button Identity")]
    [Range(0, 3)]
    public int colourIndex = 0;

    [Header("Button Visual")]
    public Renderer buttonRenderer;
    public Color pressedGlow = Color.white;
    public float pressDuration = 0.2f;

    private Material buttonMaterial;
    private Coroutine pressCoroutine;

    private static readonly string[] colourNames =
    {
        "ORANGE",
        "PURPLE",
        "BLUE",
        "GREEN"
    };

    private void Awake()
    {
        if (buttonRenderer == null)
        {
            Debug.LogError(
                "BUTTON RENDERER MISSING: " + gameObject.name,
                gameObject
            );
            return;
        }

        buttonMaterial = buttonRenderer.material;

        if (buttonMaterial.HasProperty("_EmissionColor"))
        {
            buttonMaterial.EnableKeyword("_EMISSION");
            buttonMaterial.SetColor("_EmissionColor", Color.black);
        }
    }

   public void Interact()
{
    Debug.LogError("TEST 1: PUZZLE BUTTON INTERACTED!");

    if (puzzle == null)
    {
        Debug.LogError("PUZZLE REFERENCE MISSING!");
        return;
    }
    Debug.Log(
    "BUTTON ROOM CHECK: " + GetPath(transform) +
    " | CONNECTED PUZZLE: " + puzzle.gameObject.name +
    " | CONNECTED ROOM: " + puzzle.roomNumber
);  
    Debug.LogError("TEST 2: CONNECTED TO " + puzzle.gameObject.name);

    puzzle.ButtonPressed(colourIndex);
}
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

    private void AnimateButtonPress()
    {
        if (pressCoroutine != null)
        {
            StopCoroutine(pressCoroutine);
        }

        pressCoroutine = StartCoroutine(AnimateButton());
    }

    private IEnumerator AnimateButton()
    {
        if (buttonMaterial == null ||
            !buttonMaterial.HasProperty("_EmissionColor"))
        {
            pressCoroutine = null;
            yield break;
        }

        buttonMaterial.SetColor(
            "_EmissionColor",
            pressedGlow
        );

        yield return new WaitForSeconds(pressDuration);

        buttonMaterial.SetColor(
            "_EmissionColor",
            Color.black
        );

        pressCoroutine = null;
    }

    private void OnDestroy()
    {
        if (buttonMaterial != null)
        {
            Destroy(buttonMaterial);
        }
    }
}
