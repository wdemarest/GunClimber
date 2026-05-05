using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoidSphere : MonoBehaviour
{
    GameObject player;
    
    public float gravityRange = 5f;
    public float gravityStrength = 5f;

    public ParticleSystem particles;

    void Start()
    {
        player = GameObject.Find("Player");

        gravityRange *= transform.localScale.x;
        //gravityStrength *= transform.localScale.x;

        var sh = particles.shape;
        
        sh.radius = gravityRange;


    }

    void Update()
    {
        //if player is within gravity range
        if (Vector3.Distance(transform.position, player.transform.position) < gravityRange)
        {
            //suck player in
            Vector3 direction = (transform.position - player.transform.position).normalized;
            //player.GetComponent<Rigidbody2D>().AddForce(direction * gravityStrength / Mathf.Pow(Vector3.Distance(transform.position, player.transform.position) / gravityRange, 2) * Time.deltaTime);
            player.GetComponent<Rigidbody2D>().AddForce(direction * gravityStrength * Time.deltaTime);
            Debug.Log("Sucking player in with force " + direction * gravityStrength * Time.deltaTime);
        }
    }
}
