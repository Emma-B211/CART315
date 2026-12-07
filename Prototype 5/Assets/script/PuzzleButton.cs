
using UnityEngine;
using System.Collections;

public class PuzzleButton : MonoBehaviour
{
    [Header("Button Identity")]
    [Range(0, 3)]
    public int colourIndex;

    [Header("Button Visual")]
    public Renderer buttonRenderer;
    public Color pressedGlow = Color.white;
    public float pressDuration = 0.2f;

    private sequencepuzzle puzzle;
    private Material buttonMaterial;
    private Coroutine pressCoroutine;

    private bool interactable = true;

    public void AssignPuzzle(sequencepuzzle assignedPuzzle)
    {
        if (puzzle != null && puzzle != assignedPuzzle)
        {
            Debug.LogError(
                "BUTTON ASSIGNMENT ERROR: " + gameObject.name +
                " is already assigned to another puzzle!"
            );
            return;
        }

        puzzle = assignedPuzzle;
    }

    private void Awake()
    {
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

    public void SetInteractable(bool canInteract)
    {
        interactable = canInteract;

        if (!interactable && pressCoroutine != null)
        {
            StopCoroutine(pressCoroutine);
            pressCoroutine = null;
        }

        if (!interactable && buttonMaterial != null &&
            buttonMaterial.HasProperty("_EmissionColor"))
        {
            buttonMaterial.SetColor("_EmissionColor", Color.black);
        }
    }

    

public void Interact()
{
    if (!interactable || puzzle == null)
        return;

    // Send the button press to the puzzle.
    puzzle.ButtonPressed(colourIndex);

    // Restart the glow animation.
    if (pressCoroutine != null)
        StopCoroutine(pressCoroutine);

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

    buttonMaterial.EnableKeyword("_EMISSION");
    buttonMaterial.SetColor("_EmissionColor", pressedGlow);

    yield return new WaitForSeconds(pressDuration);

    buttonMaterial.SetColor("_EmissionColor", Color.black);

    pressCoroutine = null;
}

    private void OnDestroy()
    {
        if (buttonMaterial != null)
            Destroy(buttonMaterial);
    }
}
