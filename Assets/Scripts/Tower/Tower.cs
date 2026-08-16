using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private TowerData TowerData;
    private CircleCollider2D circleCollider;
    private List<Enemy> enemyInRange;
    private Pooler projectilePool;

    private float shootTimer;

    private void Start()
    {
        circleCollider = GetComponent<CircleCollider2D>();
        circleCollider.radius = TowerData.range;
        enemyInRange = new List<Enemy>();
        projectilePool = GetComponent<Pooler>();
        shootTimer = TowerData.shootRate;
    }
    private void OnEnable()
    {
     
        Enemy.onEnemyDeath += HandleEnemyDeath;
    }
    private void OnDisable()
    {
        Enemy.onEnemyDeath -= HandleEnemyDeath;
    }
    private void Update()
    {
        shootTimer -= Time.deltaTime;
        //shoot if timer <= 0
        if (shootTimer <= 0f)
        {
            shoot();
            shootTimer = TowerData.shootRate;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, TowerData.range);//draw range around tower
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //add enemy into list
        if(collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            enemyInRange.Add(enemy);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //remove enemy from list
        if(collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if(enemyInRange.Contains(enemy))
            {
                enemyInRange.Remove(enemy);
            }
        }
    }
    private void shoot()
    {
        //remove null or inactive enemies from the list
        enemyInRange.RemoveAll(enemy => enemy == null || !enemy.gameObject.activeInHierarchy); 

        if (enemyInRange.Count > 0)
        {
            Enemy firstEnemy = enemyInRange[0];//get first enemy in range
            GameObject projectileObj = projectilePool.GetPooledObject();//get projectile from pool
            projectileObj.transform.position = transform.position;//set into tower position
            projectileObj.SetActive(true);//activate projectile

            Vector2 shootDirection = (firstEnemy.transform.position - transform.position).normalized;//get direction to enemy
            projectileObj.GetComponent<Projectile>().Shoot(TowerData, shootDirection);
        }
    }
    private void HandleEnemyDeath(Enemy enemy)
    {
        enemyInRange.Remove(enemy);
    }
}
