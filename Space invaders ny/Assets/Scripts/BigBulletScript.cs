using UnityEngine;

public class BigBulletScript : MonoBehaviour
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
        bulletRB.transform.rotation *= Quaternion.Euler(0, 0 ,250 * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy"))
        {

            Destroy(gameObject);

        }
    }

}
