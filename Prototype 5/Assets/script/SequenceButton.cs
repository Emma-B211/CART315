
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PuzzleButton))]
public class SequenceButton : MonoBehaviour
{
    [Header("Button Visual")]
    public Renderer buttonRenderer;
    public Color pressedGlow = Color.white;
    public float glowDuration = 0.2f;
    public float emissionStrength = 3f;

    private PuzzleButton button;
    private sequencepuzzle puzzle;
    private Material buttonMaterial;
    private Coroutine glowRoutine;

    private void Awake()
    {
        button = GetComponent<PuzzleButton>();

        if (buttonRenderer == null)
            buttonRenderer = GetComponentInChildren<Renderer>();

        if (buttonRenderer != null)
        {
            buttonMaterial = buttonRenderer.material;

            if (buttonMaterial.HasProperty("_EmissionColor"))
            {
                buttonMaterial.EnableKeyword("_EMISSION");
                buttonMaterial.SetColor("_EmissionColor", Color.black);
            }
        }
    }

    public void Connect(
        PuzzleButton assignedButton,
        sequencepuzzle assignedPuzzle)
    {
        button = assignedButton;
        puzzle = assignedPuzzle;

        if (button == null || puzzle == null)
        {
            Debug.LogError(name + ": Button connection failed!");
            return;
        }

        Debug.Log(
            name + " successfully connected to " + puzzle.name
        );
    }

    public void Press()
    {
        if (button == null || puzzle == null)
        {
            Debug.LogError(name + ": Button or puzzle is not connected!");
            return;
        }

        Debug.Log(
            "SEQUENCE BUTTON PRESSED: " +
            button.name +
            " | Colour: " + button.colourIndex
        );

        // Send the selected colour to the sequence puzzle.
        puzzle.ButtonPressed(button.colourIndex);

        // Show visual feedback.
        if (glowRoutine != null)
            StopCoroutine(glowRoutine);

        glowRoutine = StartCoroutine(Glow());
    }

    private IEnumerator Glow()
    {
        if (buttonMaterial == null ||
            !buttonMaterial.HasProperty("_EmissionColor"))
        {
            glowRoutine = null;
            yield break;
        }

        buttonMaterial.SetColor(
            "_EmissionColor",
            pressedGlow * emissionStrength
        );

        yield return new WaitForSeconds(glowDuration);

        buttonMaterial.SetColor("_EmissionColor", Color.black);

        glowRoutine = null;
    }

    private void OnDestroy()
    {
        if (glowRoutine != null)
            StopCoroutine(glowRoutine);

        if (buttonMaterial != null)
            Destroy(buttonMaterial);
    }
}
