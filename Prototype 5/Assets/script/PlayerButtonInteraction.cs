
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
            Debug.LogError("PlayerButtonInteraction: Player Camera is missing!");
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            interactionLayers))
        {
            PuzzleButton button =
                hit.collider.GetComponentInParent<PuzzleButton>();

            if (button != null)
            {
                button.Interact();
            }
        }
    }
}
