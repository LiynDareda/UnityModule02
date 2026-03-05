using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject Enemy;
    [SerializeField] private float spawnRate = 1.5f;
    [SerializeField] private Transform point;
    private float spawnRateDelta;

    void Awake()
    {
        spawnRateDelta = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        spawnRateDelta -= Time.deltaTime;
        if(spawnRateDelta <= 0)
        {
            spawnRateDelta = spawnRate;
            Instantiate(Enemy, point.position, point.rotation);
        }
    }
}
