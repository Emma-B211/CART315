
using UnityEngine;

public class PuzzleButton : MonoBehaviour
{
    [Header("Button Settings")]
    public sequencepuzzle puzzle;

    public int buttonIndex;

    public Renderer buttonRenderer;

    public Color normalColor = Color.gray;
    public Color activeColor = Color.cyan;

    private bool interactable = false;

    public void SetInteractable(bool value)
    {
        interactable = value;
    }

    public void Flash()
    {
        if (buttonRenderer != null)
            buttonRenderer.material.color = activeColor;
    }

    public void ResetVisual()
    {
        if (buttonRenderer != null)
            buttonRenderer.material.color = normalColor;
    }

    public void Interact()
    {
        if (!interactable)
            return;

        puzzle.ButtonPressed(buttonIndex);
    }
}
