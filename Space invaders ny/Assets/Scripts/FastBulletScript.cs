using UnityEngine;

public class FastBulletScript : MonoBehaviour
{
    Rigidbody2D bulletRB;
    [SerializeField] float bulletSpeed;
    private void Start()
    {
        bulletRB = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        bulletRB.linearVelocityY = bulletSpeed * -1;
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy"))
        {

            Destroy(gameObject);

        }
    }
}
