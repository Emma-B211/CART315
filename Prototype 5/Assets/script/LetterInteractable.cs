
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LetterInteractable : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public GameObject readingPanel;
    public TMP_Text interactionPrompt;

    [Header("Player Settings")]
    public MonoBehaviour playerController;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;
    public CursorUI cursorUI;

    private bool isReading = false;
    private bool wasCursorLocked;

    void Start()
    {
        readingPanel.SetActive(false);

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isReading)
        {
            if (Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseLetter();
            }

            return;
        }

        CheckForLetter();
    }

    void CheckForLetter()
    {
        Ray ray = playerCamera.ScreenPointToRay(
            new Vector3(Screen.width / 2f, Screen.height / 2f)
        );

        bool lookingAtLetter = false;

        if (Physics.Raycast(ray, out RaycastHit hit,
            interactionDistance))
        {
            lookingAtLetter = hit.collider.gameObject == gameObject;
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(
                lookingAtLetter
            );

            if (lookingAtLetter)
                interactionPrompt.text = "Press E to read letter";
        }

        if (lookingAtLetter &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenLetter();
        }
    }

    public void OpenLetter()
    {
        isReading = true;

        readingPanel.SetActive(true);

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);

        if (playerController != null)
            playerController.enabled = false;

        wasCursorLocked =
            Cursor.lockState == CursorLockMode.Locked;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (cursorUI != null)
    cursorUI.ShowReticle(false);
    }

    public void CloseLetter()
    {
        isReading = false;

        readingPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        Cursor.lockState = wasCursorLocked
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !wasCursorLocked;
        
        if (cursorUI != null)
    cursorUI.ShowReticle(true);
      
    }
}
