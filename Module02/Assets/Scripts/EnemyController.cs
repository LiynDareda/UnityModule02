using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] private float speed;
    private float hp = 3.0f;

    void Update()
    {
        transform.Translate(new Vector2(0f, -(speed * Time.deltaTime)));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Projectile"))
        {
            Projectile projectile = other.GetComponent<Projectile>();
            hp -= projectile.getDmg();
        }
        if(hp <= 0.0f)
        {
            Destroy(this.gameObject);
        }
    }
}
