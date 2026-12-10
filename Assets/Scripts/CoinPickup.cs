using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public float spinSpeed = 120f;

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManagerTwo.Instance.AddCoin();
            Destroy(gameObject);
        }
    }
}