using System.Collections;
using UnityEngine;

public class HammerHolder : MonoBehaviour
{
    [Header("References")]
    public Transform holdPoint;

    [Header("Controls")]
    public int clickMouseButton = 0;      // left click: pick up when empty-handed, swing when holding
    public KeyCode dropKey = KeyCode.G;

    [Header("Settings")]
    public float pickupReach = 3f;
    public float hitReach = 2.5f;
    public float swingAngle = 70f;   // how far the hammer swings down
    public float swingTime = 0.12f;  // time for each half of the swing
    public float dropForce = 2f;

    Hammer held;
    bool swinging;

    void Update()
    {
        if (held == null)
        {
            if (Input.GetMouseButtonDown(clickMouseButton)) TryPickUp();
        }
        else
        {
            if (Input.GetKeyDown(dropKey)) Drop();
            else if (Input.GetMouseButtonDown(clickMouseButton) && !swinging)
                StartCoroutine(Swing());
        }
    }

    void TryPickUp()
    {
        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, pickupReach))
            return;

        Hammer hammer = hit.collider.GetComponentInParent<Hammer>();
        if (hammer == null) return;

        held = hammer;
        held.rb.isKinematic = true;
        foreach (var c in held.colliders) c.enabled = false; // so it doesn't shove the player or block the hit ray

        held.transform.SetParent(holdPoint);
        held.transform.localPosition = Vector3.zero;
        held.transform.localRotation = Quaternion.identity;

        if (held.pickupClip) AudioSource.PlayClipAtPoint(held.pickupClip, holdPoint.position);
    }

    void Drop()
    {
        StopAllCoroutines();
        swinging = false;

        held.transform.SetParent(null);
        foreach (var c in held.colliders) c.enabled = true;
        held.rb.isKinematic = false;
        held.rb.AddForce(transform.forward * dropForce, ForceMode.Impulse);

        if (held.dropClip) AudioSource.PlayClipAtPoint(held.dropClip, held.transform.position);
        held = null;
    }

    IEnumerator Swing()
    {
        swinging = true;
        Transform h = held.transform;

        // Swing down
        for (float t = 0f; t < swingTime; t += Time.deltaTime)
        {
            h.localRotation = Quaternion.Euler(Mathf.Lerp(0f, swingAngle, t / swingTime), 0f, 0f);
            yield return null;
        }
        h.localRotation = Quaternion.Euler(swingAngle, 0f, 0f);

        // Impact
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, hitReach))
        {
            WoodPanel panel = hit.collider.GetComponentInParent<WoodPanel>();
            if (panel != null && !panel.IsRemoved)
            {
                if (held.hitClip) AudioSource.PlayClipAtPoint(held.hitClip, hit.point);
                panel.Knock(transform.forward);
            }
        }

        // Swing back
        for (float t = 0f; t < swingTime * 1.5f; t += Time.deltaTime)
        {
            h.localRotation = Quaternion.Euler(Mathf.Lerp(swingAngle, 0f, t / (swingTime * 1.5f)), 0f, 0f);
            yield return null;
        }
        h.localRotation = Quaternion.identity;

        swinging = false;
    }
}