
using UnityEngine;

public class CursorUI : MonoBehaviour
{
    public GameObject reticle;

    void Awake()
    {
        if (reticle != null)
        {
            reticle.SetActive(true);
        }
        else
        {
            Debug.LogError("Reticle is not assigned!");
        }
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ShowReticle(bool show)
    {
        if (reticle != null)
        {
            reticle.SetActive(show);
        }
    }
}
