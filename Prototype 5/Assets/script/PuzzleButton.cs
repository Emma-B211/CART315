
using UnityEngine;
using System.Collections;

public class PuzzleButton : MonoBehaviour
{
    [Header("Puzzle Reference")]
    public sequencepuzzle puzzle;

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
            Debug.LogWarning(
                "Button Renderer missing: " + gameObject.name,
                gameObject
            );
            return;
        }

        buttonMaterial = buttonRenderer.material;

        if (buttonMaterial.HasProperty("_EmissionColor"))
        {
            buttonMaterial.EnableKeyword("_EMISSION");

            // Buttons start with no emission.
            buttonMaterial.SetColor(
                "_EmissionColor",
                Color.black
            );
        }
    }

    public void Interact()
    {
        if (puzzle == null)
        {
            Debug.LogError(
                "Puzzle reference missing: " + gameObject.name
            );
            return;
        }

        if (colourIndex < 0 || colourIndex >= colourNames.Length)
        {
            Debug.LogError("Invalid button index!");
            return;
        }

        Debug.Log(
            "BUTTON: " + gameObject.name +
            " | COLOUR: " + colourNames[colourIndex] +
            " | INDEX: " + colourIndex +
            " | ROOM: " + puzzle.roomNumber
        );

        puzzle.ButtonPressed(colourIndex);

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

        // Briefly glow when pressed.
        buttonMaterial.SetColor(
            "_EmissionColor",
            pressedGlow
        );

        yield return new WaitForSeconds(pressDuration);

        // Turn completely off.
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
