
using UnityEngine;

public class PuzzleLightPanel : MonoBehaviour
{
    [Header("Light References")]
    public Light panelLight;
    public Renderer panelRenderer;

    [Header("Light Settings")]
    public Color activeColor = Color.white;
    public float activeIntensity = 4f;

    private Color originalColor;
    private Material panelMaterial;

    private void Awake()
    {
        if (panelRenderer != null)
        {
            panelMaterial = panelRenderer.material;
            originalColor = panelMaterial.color;
        }

        TurnOff();
    }

    public void TurnOn()
    {
        if (panelLight != null)
        {
            panelLight.enabled = true;
            panelLight.intensity = activeIntensity;
        }

        if (panelMaterial != null)
            panelMaterial.color = activeColor;
    }

    public void TurnOff()
    {
        if (panelLight != null)
            panelLight.enabled = false;

        if (panelMaterial != null)
            panelMaterial.color = originalColor;
    }
}
