using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int hp;
    
   

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            

            if (hp <= 0)
            {
                Destroy(gameObject);
                
            }

        }
    }
}
