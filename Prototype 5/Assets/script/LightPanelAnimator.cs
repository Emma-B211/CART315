
using UnityEngine;

public class LightPanelAnimator : MonoBehaviour
{
    [Header("Individual Lights")]
    public Renderer orangeLight;
    public Renderer purpleLight;
    public Renderer blueLight;
    public Renderer greenLight;

    [Header("Light Colours")]
    public Color orangeColor = new Color(1f, 0.35f, 0.05f);
    public Color purpleColor = new Color(0.6f, 0.1f, 1f);
    public Color blueColor = new Color(0.1f, 0.5f, 1f);
    public Color greenColor = new Color(0.1f, 1f, 0.2f);

    [Header("Brightness")]
    public float emissionStrength = 3f;

    private Renderer[] lights;
    private Color[] lightColors;

    private void Awake()
    {
        lights = new Renderer[]
        {
            orangeLight,
            purpleLight,
            blueLight,
            greenLight
        };

        lightColors = new Color[]
        {
            orangeColor,
            purpleColor,
            blueColor,
            greenColor
        };

        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] == null)
            {
                Debug.LogError("LightPanelAnimator: Light " + i +
                               " has not been assigned!");
                continue;
            }

            Material material = lights[i].material;

            if (material.HasProperty("_EmissionColor"))
                material.EnableKeyword("_EMISSION");
        }

        TurnAllOff();
    }

    public void ShowPuzzleLight(int index, bool turnOn)
    {
        if (index < 0 || index >= lights.Length)
        {
            Debug.LogError("LightPanelAnimator: Invalid light index " + index);
            return;
        }

        if (lights[index] == null)
            return;

        Material material = lights[index].material;

        if (!material.HasProperty("_EmissionColor"))
            return;

        if (turnOn)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor(
                "_EmissionColor",
                lightColors[index] * emissionStrength
            );
        }
        else
        {
            material.SetColor("_EmissionColor", Color.black);
        }
    }

    public void TurnAllOff()
    {
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i] != null)
                ShowPuzzleLight(i, false);
        }
    }
}
