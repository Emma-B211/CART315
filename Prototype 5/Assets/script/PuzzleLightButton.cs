
using UnityEngine;
using System.Collections;

public class PuzzleLightButton : MonoBehaviour
{
    [Header("Button Settings")]
    public int buttonIndex;

    [SerializeField] private sequencepuzzle puzzleSequence;

    [Header("Visual References")]
    public Light buttonLight;
    public Renderer buttonRenderer;

    [Header("Light Settings")]
    public Color activeColor = Color.white;
    public float activeIntensity = 4f;
    public float flashDuration = 0.5f;

    private Color originalColor;
    private Material buttonMaterial;
    private bool interactable = false;

    private void Awake()
    {
        if (puzzleSequence == null)
            puzzleSequence = GetComponentInParent<sequencepuzzle>();

        if (buttonRenderer != null)
        {
            buttonMaterial = buttonRenderer.material;
            originalColor = buttonMaterial.color;
        }

        if (buttonLight != null)
            buttonLight.enabled = false;
    }

    private void OnMouseDown()
    {
        if (!interactable)
            return;

        if (puzzleSequence != null)
            puzzleSequence.ButtonPressed(buttonIndex);
    }

    public void SetInteractable(bool state)
    {
        interactable = state;
    }

    public void ResetVisual()
    {
        SetLit(false);
    }

    public void Flash()
    {
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        SetLit(true);
        yield return new WaitForSeconds(flashDuration);
        SetLit(false);
    }

    public void SetLit(bool lit)
    {
        if (buttonLight != null)
        {
            buttonLight.enabled = lit;

            if (lit)
                buttonLight.intensity = activeIntensity;
        }

        if (buttonMaterial != null)
            buttonMaterial.color = lit ? activeColor : originalColor;
    }
}
