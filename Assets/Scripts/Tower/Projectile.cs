using UnityEngine;

public class Projectile : MonoBehaviour
{
    private TowerData towerData;   
    Vector3 shootDirection;
    private float projectileDuration;

    void Update()
    {
        //timeout for bullet
        if (projectileDuration <= 0)
        {
            gameObject.SetActive(false);
        }
        else
        {
            //move projectile
            projectileDuration -= Time.deltaTime;
            transform.position += new Vector3(shootDirection.x, shootDirection.y) * towerData.projectileSpeed * Time.deltaTime;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            enemy.TakeDamage(towerData.damage);
            gameObject.SetActive(false);
        }
    }
    public void Shoot(TowerData towerData, Vector3 shootDirection)
    {
        this.towerData = towerData;
        this.shootDirection = shootDirection;
        projectileDuration = towerData.projectileDuration;
        //set projectile size
        transform.localScale = new Vector3(towerData.projectileSize, towerData.projectileSize, 1f);
    }
}
