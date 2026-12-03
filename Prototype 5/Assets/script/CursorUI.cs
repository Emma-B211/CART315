
using UnityEngine;

public class CursorUI : MonoBehaviour
{
    public GameObject reticle;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        reticle.SetActive(true);
    }

    public void ShowReticle(bool show)
    {
        reticle.SetActive(show);
    }
}
