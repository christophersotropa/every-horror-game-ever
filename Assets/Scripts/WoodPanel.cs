using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WoodPanel : MonoBehaviour
{
    [Header("Physics")]
    public float popForce = 3f;       // how hard it's knocked away
    public float upForce = 1f;
    public float destroyAfter = 0f;   // seconds; 0 = keep forever

    [Header("Collider cleanup")]
    public bool disableCollidersWhenSettled = true;
    public float minSettleDelay = 0.5f; // wait at least this long after being knocked off
    public float maxSettleWait = 5f;    // give up waiting and disable anyway after this long

    [Header("Sounds")]
    public AudioClip breakClip;       // plays when knocked off
    public AudioClip landClip;        // plays the first time it hits something after falling
    [Range(0f, 1f)] public float breakVolume = 1f;
    [Range(0f, 1f)] public float landVolume = 0.7f;
    public float minLandSpeed = 1.5f; // ignore tiny bumps

    public bool IsRemoved { get; private set; }
    public event Action<WoodPanel> Removed;

    Rigidbody rb;
    Collider[] colliders;
    bool hasLanded;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
        rb.isKinematic = true; // stays fixed until knocked off
    }

    public void Knock(Vector3 direction)
    {
        if (IsRemoved) return;
        IsRemoved = true;

        if (breakClip) AudioSource.PlayClipAtPoint(breakClip, transform.position, breakVolume);

        transform.SetParent(null); // so it falls on its own, not with its parent
        rb.isKinematic = false;
        rb.AddForce(direction.normalized * popForce + Vector3.up * upForce, ForceMode.Impulse);
        rb.AddTorque(UnityEngine.Random.insideUnitSphere * 2f, ForceMode.Impulse);

        Removed?.Invoke(this);

        if (disableCollidersWhenSettled)
            StartCoroutine(SettleAndDisable());

        if (destroyAfter > 0f) Destroy(gameObject, destroyAfter);
    }

    IEnumerator SettleAndDisable()
    {
        yield return new WaitForSeconds(minSettleDelay);

        float waited = minSettleDelay;
        while (!rb.IsSleeping() && waited < maxSettleWait)
        {
            waited += Time.deltaTime;
            yield return null;
        }

        // Freeze in place, then turn the colliders off
        rb.isKinematic = true;
        foreach (var c in colliders)
            if (c != null) c.enabled = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!IsRemoved || hasLanded) return;
        if (collision.relativeVelocity.magnitude < minLandSpeed) return;

        hasLanded = true;
        if (landClip) AudioSource.PlayClipAtPoint(landClip, transform.position, landVolume);
    }
}