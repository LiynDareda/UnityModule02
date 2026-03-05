using UnityEngine;

public class Base : MonoBehaviour
{
    [SerializeField] private GameObject Spawner;
    private int hp = 5;
    private GameObject Enemies;
    private bool finished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Enemy"))
        {
            hp -= 1;
            Destroy(other.gameObject);
            if(hp <= 0)
            {
                Debug.Log("Game Over");
                Destroy(Spawner.gameObject);
                finished = true;
            }
        }
    }

    private void Update()
    {
        if(finished)
        {
            Enemies = GameObject.FindWithTag("Enemy");
            Destroy(Enemies);
        }
    }
}
