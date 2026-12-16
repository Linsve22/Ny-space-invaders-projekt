using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public bool walkingRight;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject[] enemies;
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemy in enemies)
        {
            enemy.GetComponent<EnemyMovement>().walkingRight = false;
        }
    }
}
