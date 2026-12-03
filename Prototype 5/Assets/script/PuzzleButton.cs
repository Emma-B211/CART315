
using UnityEngine;

public class PuzzleButton : MonoBehaviour
{
    [Header("Puzzle Reference")]
    public sequencepuzzle puzzle;

    [Header("Button Settings")]
    [Range(0, 3)]
    public int colourIndex;

    [Header("Button Visual")]
    public Renderer buttonRenderer;

    public Color buttonColour;
    public Color pressedGlow = Color.white;

    [Header("Press Settings")]
    public float pressDuration = 0.15f;

    private Material buttonMaterial;
    private Color originalEmission;

    private bool isAnimating = false;

    private void Start()
    {
        if (buttonRenderer != null)
        {
            buttonMaterial = buttonRenderer.material;

            buttonMaterial.EnableKeyword("_EMISSION");

            originalEmission = buttonMaterial.GetColor("_EmissionColor");
        }
    }

    public void Interact()
    {
        if (puzzle == null)
        {
            Debug.LogWarning(name + ": Puzzle reference missing!");
            return;
        }

        puzzle.ButtonPressed(colourIndex);

        StartCoroutine(AnimateButton());
    }

    private System.Collections.IEnumerator AnimateButton()
    {
        if (buttonMaterial == null || isAnimating)
            yield break;

        isAnimating = true;

        buttonMaterial.SetColor(
            "_EmissionColor",
            pressedGlow * 2f
        );

        yield return new WaitForSeconds(pressDuration);

        buttonMaterial.SetColor(
            "_EmissionColor",
            originalEmission
        );

        isAnimating = false;
    }

    private void OnMouseDown()
    {
        Interact();
    }
}
