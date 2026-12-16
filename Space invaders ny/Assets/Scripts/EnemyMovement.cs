using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public bool walkingRight;


    Rigidbody2D enemyRb;
    [SerializeField] float enemyMoveSpeed;

    private void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if(collision.gameObject.CompareTag("LeftWall"))
        {
            GameObject[] enemies;
            enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (var enemy in enemies)
            {
                Vector2 position = enemy.transform.position;
                position.y += -1;
                enemy.transform.position = position;
                
                enemy.GetComponent<EnemyMovement>().walkingRight = true;

            }
        }

        if (collision.gameObject.CompareTag("RightWall"))
        {
            GameObject[] enemies;
            enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (var enemy in enemies)
            {
                Vector2 position = enemy.transform.position;
                position.y += -1;
                enemy.transform.position = position;
                enemy.GetComponent<EnemyMovement>().walkingRight = false;
            }
        }

    }

    private void FixedUpdate()
    {
        if (walkingRight)
        {
            enemyRb.linearVelocityX = enemyMoveSpeed;
        }
        else
        {
            enemyRb.linearVelocityX = -enemyMoveSpeed;
        }
    }
}
