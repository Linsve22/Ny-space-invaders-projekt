using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class Redshipbehaviour : MonoBehaviour
{
    Rigidbody2D redshipRb;
    bool goingRight;
    [SerializeField] float moveSpeed;
    [SerializeField] int redShipHp;
    [SerializeField] List<int> pointScores;
    private void Start()
    {
        redshipRb = GetComponent<Rigidbody2D>();
        if(transform.position.x < 0)
        {
            goingRight = true;
        }
    }
    private void FixedUpdate()
    {
        if (goingRight)
        {
            redshipRb.linearVelocityX = moveSpeed;
        }
        else
        {
            redshipRb.linearVelocityX = moveSpeed * -1;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            FindAnyObjectByType<Pointscript>().AddScore(pointScores[Random.Range(0, pointScores.Count)]);
            Destroy(gameObject);
        }
    }


}
