using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Hammer : MonoBehaviour
{
    public AudioClip hitClip;      // noise when it hits a panel
    public AudioClip pickupClip;
    public AudioClip dropClip;

    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Collider[] colliders;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }
}