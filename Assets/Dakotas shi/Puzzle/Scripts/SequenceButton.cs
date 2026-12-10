using UnityEngine;


public class SequenceButton : MonoBehaviour
{
    public string prompt = "Press button";
    public SequencePuzzle puzzle;

    
    public float pushDepth = 0.03f;

    private Renderer rend;
    private Color normalColor;
    private Vector3 startPosition;

    void Start()
    {
        rend = GetComponent<Renderer>();
        normalColor = rend.material.color;
        startPosition = transform.localPosition;
    }

    public void Use()
    {
        puzzle.ButtonPressed(this);
    }

    
    public void Flash(Color color)
    {
        rend.material.color = color;
        transform.localPosition = startPosition + new Vector3(0, 0, pushDepth);

        CancelInvoke("ResetButton");
        Invoke("ResetButton", 0.3f);
    }

    void ResetButton()
    {
        rend.material.color = normalColor;
        transform.localPosition = startPosition;
    }

    
    public void SetColor(Color color)
    {
        CancelInvoke("ResetButton");
        normalColor = color;
        ResetButton();
    }
}
