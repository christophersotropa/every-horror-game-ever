using UnityEngine;

// makes a light (and its glowing tube) randomly flicker like a dying fluorescent light
public class SawLightFlicker : MonoBehaviour
{
    // how long it stays steady between flickers (random between these)
    public float minSteadyTime = 0.5f;
    public float maxSteadyTime = 4f;

    // most quick blinks in one flicker
    public int maxBlinks = 4;

    // optional: the glowing tube, so it blinks with the light
    public Renderer tubeRenderer;

    private Light myLight;
    private float normalBrightness;
    private Material tubeMaterial;
    private Color normalGlow;

    private float timer;
    private int blinksLeft = 0;
    private bool isDim = false;

    void Start()
    {
        myLight = GetComponent<Light>();
        normalBrightness = myLight.intensity;

        if (tubeRenderer != null)
        {
            tubeMaterial = tubeRenderer.material;
            normalGlow = tubeMaterial.GetColor("_EmissionColor");
        }

        timer = Random.Range(minSteadyTime, maxSteadyTime);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0)
        {
            return;
        }

        if (isDim)
        {
            // turn back on
            SetBrightness(1f);
            isDim = false;
            blinksLeft--;

            if (blinksLeft > 0)
            {
                timer = Random.Range(0.03f, 0.15f); // quick, another blink is coming
            }
            else
            {
                timer = Random.Range(minSteadyTime, maxSteadyTime); // done, stay steady for a while
            }
        }
        else
        {
            // start a flicker if we're not in one
            if (blinksLeft == 0)
            {
                blinksLeft = Random.Range(1, maxBlinks + 1);
            }

            // go dim for a split second
            SetBrightness(Random.Range(0f, 0.3f));
            isDim = true;
            timer = Random.Range(0.03f, 0.12f);
        }
    }

    void SetBrightness(float amount)
    {
        myLight.intensity = normalBrightness * amount;

        if (tubeMaterial != null)
        {
            tubeMaterial.SetColor("_EmissionColor", normalGlow * amount);
        }
    }
}
