using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 direction;
    private float speed;

    public void SetProjectile(Vector3 dir, float projectileSpeed)
    {
        direction = dir;
        speed = projectileSpeed;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void Start()
    {
        Destroy(gameObject, 10f);
    }
}
