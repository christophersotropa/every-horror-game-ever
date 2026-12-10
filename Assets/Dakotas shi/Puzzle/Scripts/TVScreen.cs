using UnityEngine;

// an old TV that's off at first, shows the Supervisor while the tape plays,
// and turns back off when the tape is over
public class TVScreen : MonoBehaviour
{
    // the screen (a Quad) and the picture to show on it
    public Renderer screenRenderer;
    public Texture characterImage;

    // optional: a point light in front of the screen so the TV lights up the room
    public Light screenGlow;

    // optional: sound that plays while the TV is on (like static)
    public AudioSource tvSound;

    private SawGameMaster gameMaster;
    private Material screenMaterial;
    private float glowBrightness;
    private bool isOn = false;

    void Start()
    {
        gameMaster = FindAnyObjectByType<SawGameMaster>();
        screenMaterial = screenRenderer.material;

        if (screenGlow != null)
        {
            glowBrightness = screenGlow.intensity;
        }

        TurnOff();
    }

    void Update()
    {
        // only switch when it changes, so the sound doesn't restart every frame
        if (gameMaster.IsTapePlaying() && !isOn)
        {
            TurnOn();
        }
        else if (!gameMaster.IsTapePlaying() && isOn)
        {
            TurnOff();
        }
    }

    void TurnOn()
    {
        isOn = true;
        screenMaterial.mainTexture = characterImage;
        screenMaterial.color = Color.white;

        if (screenGlow != null)
        {
            screenGlow.intensity = glowBrightness;
        }
        if (tvSound != null)
        {
            tvSound.Play();
        }
    }

    void TurnOff()
    {
        isOn = false;
        screenMaterial.mainTexture = null;
        screenMaterial.color = Color.black;

        if (screenGlow != null)
        {
            screenGlow.intensity = 0;
        }
        if (tvSound != null)
        {
            tvSound.Stop();
        }
    }
}