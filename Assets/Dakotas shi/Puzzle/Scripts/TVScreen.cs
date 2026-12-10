using UnityEngine;


public class TVScreen : MonoBehaviour
{
    
    public Renderer screenRenderer;
    public Texture characterImage;

    
    public Light screenGlow;

    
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