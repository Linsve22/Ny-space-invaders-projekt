using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Transform respawnPoint;
    public int numberOfLives;
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("EnemyBullet"))
        {

            StartCoroutine(DIE());

        }

    }

    IEnumerator DIE()
    {
        numberOfLives--;
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<PlayerControls>().enabled = false;
        transform.position = respawnPoint.position;

        yield return new WaitForSeconds(0.2f);

        GetComponent<PlayerControls>().enabled = true;
        GetComponent<SpriteRenderer>().enabled=true;


    }
}
