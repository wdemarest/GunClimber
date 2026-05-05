using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 3;
    public float boostOnHit = 0f;

    public float contactDamage = 1f;
    public float contactKnockback = 2f;

    public bool destroyedOnContact = true;

    public float minSize = 1f;
    public float maxSize = 6f;

    GameObject player;

    void Start()
    {
        player = GameObject.Find("Player");

        transform.localScale *= Random.Range(minSize, maxSize);
    }

    // Update is called once per frame
    void Update()
    {
        //move towards player
        //Vector3 direction = (player.transform.position - transform.position).normalized;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Player")
        {

            //knock player back
            Vector3 direction = (player.transform.position - (Vector3)collision.contacts[0].point).normalized;
            player.GetComponent<Rigidbody2D>().AddForce(direction * contactKnockback, ForceMode2D.Impulse);

            //damage player
            player.GetComponent<Player>().TakeDamage(contactDamage);

            //destroy self
            if (destroyedOnContact) Destroy(gameObject);
        }
    }
}
