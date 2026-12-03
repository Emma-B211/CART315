
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class LetterInteractable : MonoBehaviour
{
    [Header("Player References")]
    public Camera playerCamera;
    public MonoBehaviour playerController;
    public CursorUI cursorUI;

    [Header("UI References")]
    public GameObject readingPanel;
    public TMP_Text interactionPrompt;
    public TMP_Text letterContent;

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;

    [TextArea(10, 20)]
    public string letterText =
        "Hello [Test Subject Name Here],\n\n" +
        "You've been chosen to partake in this experiment.\n\n" +
        "Before you ask why, if you allow us to collect the data of " +
        "your success, we promise to let you go and reunite with your family.\n\n" +
        "We appreciate your cooperation.\n\n" +
        "                         - Head Scientist.";

    private bool isReading = false;
    private bool lookingAtLetter = false;

    
private void Start()
{
    isReading = false;
    lookingAtLetter = false;

    if (readingPanel != null)
        readingPanel.SetActive(false);

    if (interactionPrompt != null)
        interactionPrompt.gameObject.SetActive(false);

    if (cursorUI != null)
        cursorUI.ShowReticle(true);
}


    private void Update()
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

        if (lookingAtLetter &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenLetter();
        }
    }

    private void CheckForLetter()
    {
        lookingAtLetter = false;

        if (playerCamera == null)
            return;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            bool hitLetter =
                hit.transform == transform ||
                hit.transform.IsChildOf(transform) ||
                transform.IsChildOf(hit.transform);

            if (hitLetter)
            {
                lookingAtLetter = true;
            }
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(lookingAtLetter);
        }
    }

  
public void OpenLetter()
{
    Debug.Log("Opening letter...");

    isReading = true;

    // Show the reading panel
    readingPanel.SetActive(true);

    // Force the text object to display
    letterContent.gameObject.SetActive(true);
    letterContent.enabled = true;

    // Force visible text settings for testing
    letterContent.text = letterText;
letterContent.color = Color.magenta;
letterContent.fontSize = 24;
letterContent.alpha = 1f;
letterContent.textWrappingMode = TextWrappingModes.Normal;
letterContent.overflowMode = TextOverflowModes.Overflow;

letterContent.ForceMeshUpdate();
    // Refresh the text mesh
    letterContent.ForceMeshUpdate();

    // Hide interaction prompt
    interactionPrompt.gameObject.SetActive(false);

    // Disable player movement
    playerController.enabled = false;

    // Unlock cursor
    cursorUI.ShowReticle(false);
    cursorUI.UnlockCursor();

    Debug.Log("Letter text displayed: " + letterContent.text);
}

    public void CloseLetter()
    {
        isReading = false;

        if (readingPanel != null)
            readingPanel.SetActive(false);

        if (playerController != null)
            playerController.enabled = true;

        if (cursorUI != null)
        {
            cursorUI.ShowReticle(true);
            cursorUI.LockCursor();
        }
    }
}
