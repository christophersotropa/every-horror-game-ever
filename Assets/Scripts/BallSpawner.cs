using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public int count = 300;
    public Vector3 areaSize = new Vector3(10, 3, 10);

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-areaSize.x / 2, areaSize.x / 2),
                Random.Range(-areaSize.y / 2, areaSize.y / 2),
                Random.Range(-areaSize.z / 2, areaSize.z / 2));

            Instantiate(ballPrefab, transform.position + offset, Random.rotation);
        }
    }
}