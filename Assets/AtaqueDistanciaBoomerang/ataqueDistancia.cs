using UnityEngine;

public class ataqueDistancia : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float bulletSpeed = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 direction = transform.right;

            Shoot(direction);
        }
    }

    void Shoot(Vector3 direction)
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        Projectile projectile = bullet.GetComponent<Projectile>();

        projectile.SetProjectile(direction, bulletSpeed);
    }
}
