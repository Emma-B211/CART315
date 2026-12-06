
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
            Debug.LogError("Player camera is missing!");
            return;
        }

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            interactionDistance,
            interactionLayers,
            QueryTriggerInteraction.Ignore
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        Debug.Log("========== RAYCAST DEBUG ==========");

        if (hits.Length == 0)
        {
            Debug.Log("NO COLLIDERS HIT!");
            return;
        }

        foreach (RaycastHit hit in hits)
        {
            Debug.Log(
                "HIT OBJECT: " + hit.collider.gameObject.name +
                " | DISTANCE: " + hit.distance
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

                Debug.Log("==================================");
                return;
            }
        }

        Debug.Log("NO PUZZLE BUTTON FOUND IN RAYCAST!");
        Debug.Log("==================================");
    }
}
