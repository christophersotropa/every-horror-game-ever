using System.Collections;
using UnityEngine;

// One button for the SequencePuzzle. Pushes in and flashes when pressed.
public class SequenceButton : PuzzleInteractable
{
    public SequencePuzzle puzzle;

    [Tooltip("How far it pushes in. Make it negative if it pops OUT instead of in.")]
    public float pushDepth = 0.03f;

    Renderer rend;
    Color baseColor;
    Vector3 restPosition;

    void Reset()
    {
        prompt = "Press button";
    }

    void Awake()
    {
        rend = GetComponent<Renderer>();
        if (rend != null) baseColor = rend.material.color;
        restPosition = transform.localPosition;
    }

    public override bool CanInteract => puzzle != null && !puzzle.Solved;

    public override void Interact()
    {
        puzzle.Press(this);
    }

    public void Flash(Color c)
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(c));
    }

    public void SetColor(Color c)
    {
        StopAllCoroutines();
        transform.localPosition = restPosition;
        baseColor = c;
        if (rend != null) rend.material.color = c;
    }

    IEnumerator FlashRoutine(Color c)
    {
        // push in a little along the button's blue (Z) arrow, flash, then pop back out
        transform.localPosition = restPosition + transform.localRotation * Vector3.forward * pushDepth;
        if (rend != null) rend.material.color = c;

        yield return new WaitForSeconds(0.3f);

        transform.localPosition = restPosition;
        if (rend != null) rend.material.color = baseColor;
    }
}
