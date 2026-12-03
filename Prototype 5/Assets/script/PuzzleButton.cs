
using UnityEngine;

public class PuzzleButton : MonoBehaviour
{
    [Header("Puzzle Reference")]
    public sequencepuzzle puzzle;

    [Header("Button Colour")]
    [Range(0, 3)]
    public int colourIndex;

    public void Interact()
    {
        if (puzzle == null)
        {
            Debug.LogWarning("Puzzle reference is missing!");
            return;
        }

        puzzle.ButtonPressed(colourIndex);
    }

    private void OnMouseDown()
    {
        Interact();
    }
}
