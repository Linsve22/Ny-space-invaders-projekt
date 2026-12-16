using UnityEngine;
using System.Collections.Generic;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] List<GameObject> enemyBullet;
    float timer;
    private void Start()
    {
        timer = Random.Range(2, 5);
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        timer = Random.Range(2, 5);
        Instantiate(enemyBullet[Random.Range(0,enemyBullet.Count)], transform.position , Quaternion.identity);
    }
}
