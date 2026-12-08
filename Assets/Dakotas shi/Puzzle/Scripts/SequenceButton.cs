using UnityEngine;

// one of the buttons for the SequencePuzzle. pushes in and flashes a color when pressed
public class SequenceButton : MonoBehaviour
{
    public string prompt = "Press button";
    public SequencePuzzle puzzle;

    // how far it pushes in (make it negative if it pops OUT instead)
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

    // push in + change color, then go back to normal after 0.3 seconds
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

    // changes the button's color for good (green when the puzzle is solved)
    public void SetColor(Color color)
    {
        CancelInvoke("ResetButton");
        normalColor = color;
        ResetButton();
    }
}
