using UnityEngine;
using System;
using System.Collections.Generic;

public class TurretController : MonoBehaviour
{
    [SerializeField] private GameObject _projectile;
    [SerializeField] private float dmg = 0f;
    [SerializeField] private float rateOfFire = 1f;
    [SerializeField] private Transform point;
    private float fireRateDelta;
    private GameObject target;
    private List<GameObject> enemies = new List<GameObject>();
   
    private void Awake()
    {
        fireRateDelta = 0f;
        target = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Enemy"))
        {
            enemies.Add(other.gameObject);
            if(target == null)
                target = other.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Enemy"))
        {
            if(other.gameObject == target)
                target = null;
            enemies.Remove(other.gameObject);
        }
    }

    private void findTarget()
    {
        if(target == null)
            return;
        float closestTarget = Vector2.Distance(point.transform.position, target.transform.position);
        foreach(GameObject enemy in enemies)
        {
            if(closestTarget > Vector2.Distance(point.transform.position, enemy.transform.position))
                target = enemy;
        }
    }

    void Update()
    {
        fireRateDelta -= Time.deltaTime;
        findTarget();
        if(fireRateDelta <= 0 && target != null)
        {
            fireRateDelta = rateOfFire;
            var bulletInstance = Instantiate(_projectile, point.position, point.rotation);
            var projectile = bulletInstance.GetComponent<Projectile>();
            projectile.setDmg(dmg);
            if (projectile != null)
            {
                projectile.SetDirection(target.transform.position);
            }
        }
    }
}
