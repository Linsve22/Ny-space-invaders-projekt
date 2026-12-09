using UnityEngine;

public class Bullet : MonoBehaviour
{
    Rigidbody2D bulletRB;
    float bulletSpeed;
    float killTimer;
    void Start()
    {
        bulletRB = GetComponent<Rigidbody2D>();
        bulletSpeed = FindAnyObjectByType<PlayerControls>().bulletSpeed;
    }

    private void FixedUpdate()
    {
        bulletRB.linearVelocityY = bulletSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        FindAnyObjectByType<PlayerControls>().shootCooldown = 0;
        Destroy(gameObject);
    }

    private void Update()
    {

        killTimer += Time.deltaTime;
        if (killTimer > 2)
        {
            Destroy(gameObject);
        }

    }

}
