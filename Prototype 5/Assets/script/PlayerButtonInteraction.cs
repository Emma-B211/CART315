
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerButtonInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public Camera playerCamera;
    public float interactionDistance = 3f;
    public LayerMask interactionLayers = ~0;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    private void TryInteract()
{
    if (playerCamera == null)
    {
        Debug.LogError("Player camera missing!");
        return;
    }

    Ray ray = new Ray(
        playerCamera.transform.position,
        playerCamera.transform.forward
    );

    RaycastHit hit;

    if (Physics.Raycast(
        ray,
        out hit,
        interactionDistance,
        interactionLayers,
        QueryTriggerInteraction.Ignore))
    {
        Debug.Log(
            "RAYCAST HIT: " + hit.collider.name
        );

        PuzzleButton button =
            hit.collider.GetComponent<PuzzleButton>();

        if (button == null)
        {
            button =
                hit.collider.GetComponentInParent<PuzzleButton>();
        }

        if (button != null)
        {
            Debug.Log(
                "SELECTED BUTTON: " + button.gameObject.name +
                " | INDEX: " + button.colourIndex
            );

            button.Interact();
        }
        else
        {
            Debug.Log("The object hit does not contain a PuzzleButton.");
        }
    }
    else
    {
        Debug.Log("Nothing detected by raycast.");
    }
}
}
