
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LetterInteractable : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public GameObject readingPanel;
    public TMP_Text interactionPrompt;
    public TMP_Text letterContent;

    [Header("Letter Settings")]
    [TextArea(10, 20)]
    public string letterText =
        "Hello [Test Subject Name Here],\n\n" +
        "You've been chosen to partake in this experiment.\n\n" +
        "Before you ask why, if you allow us to collect the data of\n" +
        "your success, we promise to let you go and reunite with your family.\n\n" +
        "We appreciate your cooperation.\n\n" +
        "\t-Head Scientist.";

    [Header("Player Settings")]
    public MonoBehaviour playerController;
    public CursorUI cursorUI;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;

    private bool isReading = false;

    void Awake()
    {
        if (readingPanel != null)
            readingPanel.SetActive(false);

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);
    }

    void Start()
    {
        if (cursorUI != null)
            cursorUI.ShowReticle(true);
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
        if (playerCamera == null)
            return;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        bool lookingAtLetter = false;

        if (Physics.Raycast(ray, out RaycastHit hit,
            interactionDistance))
        {
            Transform hitTransform = hit.collider.transform;

            lookingAtLetter =
                hitTransform == transform ||
                hitTransform.IsChildOf(transform) ||
                transform.IsChildOf(hitTransform);
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(lookingAtLetter);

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
        if (isReading || readingPanel == null || letterContent == null)
            return;

        isReading = true;

        // Display the letter
        letterContent.text = letterText;
        readingPanel.SetActive(true);

        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);

        if (cursorUI != null)
            cursorUI.ShowReticle(false);

        // Stop player movement
        if (playerController != null)
            playerController.enabled = false;

        // Unlock mouse for reading
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseLetter()
    {
        if (!isReading)
            return;

        isReading = false;

        readingPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        if (cursorUI != null)
            cursorUI.ShowReticle(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
