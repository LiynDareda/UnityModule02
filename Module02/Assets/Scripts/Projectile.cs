using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed= 0.3f;
    private float dmg = 0;
    private Vector3 direction;

    public void SetDirection(Vector3 targetPosition)
    {
        direction = targetPosition - transform.position;
        direction.Normalize();
    }
    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Enemy"))
        {
            Destroy(this.gameObject);
        }
    }

    public void setDmg(float n)
    {
        this.dmg = n;
    }

    public float getDmg()
    {
        return dmg;
    }
}