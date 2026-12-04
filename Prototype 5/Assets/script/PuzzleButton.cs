
using UnityEngine;
using System.Collections;

public class PuzzleButton : MonoBehaviour
{
    public LabLoopManager manager;

    [Header("Puzzle Reference")]
    public sequencepuzzle puzzle;

    [Range(0, 3)]
    public int colourIndex = 0;

    [Header("Button Visual")]
    public Renderer buttonRenderer;
    public Color pressedGlow = Color.white;
    public float pressDuration = 0.2f;

    private Material buttonMaterial;
    private Color originalEmission;
    private Coroutine pressCoroutine;

    private void Awake()
    {
        if (buttonRenderer != null)
        {
            buttonMaterial = buttonRenderer.material;

            if (buttonMaterial.HasProperty("_EmissionColor"))
            {
                originalEmission = buttonMaterial.GetColor("_EmissionColor");
            }
        }
    }

    public void Interact()
    {
        if (puzzle == null)
        {
            Debug.LogError("PuzzleButton: Puzzle reference is missing!");
            return;
        }

        puzzle.ButtonPressed(colourIndex);

        if (pressCoroutine != null)
            StopCoroutine(pressCoroutine);

        pressCoroutine = StartCoroutine(AnimateButton());
    }

    private IEnumerator AnimateButton()
    {
        if (buttonMaterial == null ||
            !buttonMaterial.HasProperty("_EmissionColor"))
            yield break;

        buttonMaterial.EnableKeyword("_EMISSION");
        buttonMaterial.SetColor("_EmissionColor", pressedGlow);

        yield return new WaitForSeconds(pressDuration);

        buttonMaterial.SetColor("_EmissionColor", originalEmission);

        pressCoroutine = null;
    }
}
