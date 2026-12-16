
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class redshipSpawning: MonoBehaviour
{
    [SerializeField] GameObject redShipPrefab;
    [SerializeField] List<Transform> spawnPoint;
    
    float Timer;
    public void spawnspaceship()
    {

        Instantiate(redShipPrefab, spawnPoint[Random.Range(0, spawnPoint.Count)].position, Quaternion.identity);
        Timer = Random.Range(30, 81);

    }
    private void Start()
    {
        Timer = Random.Range(10, 46);
    }

    private void Update()
    {
        Timer -= Time.deltaTime;
        if(Timer <= 0)
        {
            spawnspaceship();

        }
    }


}
