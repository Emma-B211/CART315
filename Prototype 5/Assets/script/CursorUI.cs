
using UnityEngine;

public class CursorUI : MonoBehaviour
{
    [Header("Reticle Reference")]
    [SerializeField] private GameObject reticle;

    private void Awake()
    {
        if (reticle == null)
        {
            Debug.LogError("CursorUI: Drag PlayerReticle into the Reticle field in the Inspector.", this);
            return;
        }

        reticle.SetActive(true);
    }

    private void Start()
    {
        LockCursor();
    }

    public void ShowReticle(bool show)
    {
        if (reticle == null)
            return;

        reticle.SetActive(show);
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
