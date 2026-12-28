using System;
using Unity.VisualScripting;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] GameObject explosion;
    [SerializeField] GameObject rocket;
    private GameObject owner;

    void FixedUpdate()
    {
        Move();
    }

    public void Instantiate(Quaternion rotation, GameObject owner)
    {
        transform.rotation = rotation;
        this.owner = owner;
    }

    private void Move()
    {
        rb.linearVelocity = transform.up * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Barrier") || collision.gameObject.CompareTag("Player"))
        {
            if(collision.gameObject == owner)
            {
                return;
            }

            speed = 0f;
            explosion.SetActive(true);
            rocket.SetActive(false);
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if(collision.gameObject == owner)
            {
                return;
            }

            PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.TakeDamage();
            }
        }
        Destroy(this.gameObject, 1f);
    }
}
