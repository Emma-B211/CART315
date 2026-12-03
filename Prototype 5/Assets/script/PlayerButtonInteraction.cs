
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerButtonInteraction : MonoBehaviour
{
    [Header("Player Camera")]
    public Camera playerCamera;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;

    public LayerMask interactionLayers = ~0;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            CheckForButton();
        }
    }

    private void CheckForButton()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("Player Camera is not assigned!");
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
            PuzzleButton button =
                hit.collider.GetComponentInParent<PuzzleButton>();

            if (button != null)
            {
                button.Interact();

                Debug.Log("Pressed puzzle button: " + button.name);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (playerCamera == null)
            return;

        Gizmos.color = Color.yellow;

        Gizmos.DrawRay(
            playerCamera.transform.position,
            playerCamera.transform.forward * interactionDistance
        );
    }
}
