using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public float kick = 10f;
    public float clipSize = 4f;
    public float ammoReserve = 16f;
    public float reloadDuration = 2f;
    public float fov = 15f;
    public float heatPerShot = 0.3f;


    public bool isHeld = false;

    public float reloadTimeRemaining = 0;
    public float loadedAmmo = 0f;


    public GameObject MuzzleFlashPrefab;
    public GameObject BulletLinePrefab;
    Player player;

    public AudioSource fireAudioSource;
    public AudioSource reloadAudioSource;

    public float Angle
    {
        get
        {
            return transform.eulerAngles.z;
        }
        set
        {
            transform.eulerAngles = new Vector3(0, 0, value);
        }
    }

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();

        loadedAmmo = clipSize;
    }

    void Update()
    {
        if (reloadTimeRemaining > 0f)
        {
            reloadTimeRemaining -= Time.deltaTime;
            if (reloadTimeRemaining <= 0f)
            {
                float ammoNeeded = clipSize - loadedAmmo;
                if (ammoReserve >= ammoNeeded)
                {
                    loadedAmmo += ammoNeeded;
                    ammoReserve -= ammoNeeded;
                }
                else
                {
                    loadedAmmo += ammoReserve;
                    ammoReserve = 0f;
                }
            }
        }
    }

    public void Fire()
    {
        bool overheated = player.heat > 1f;

        //sfx
        //fireAudioSource.pitch = overheated ? 0.5f : 1f;
        //fireAudioSource.pitch -= Random.value * 0.2f;

        fireAudioSource.pitch = 0.75f + (player.heat * 0.5f);
        fireAudioSource.pitch = overheated ? 0.5f : fireAudioSource.pitch;
        fireAudioSource.Play();

        loadedAmmo -= 1f;

        if (overheated) return;

        player.heat += heatPerShot;

        //raycast and damage
        LayerMask mask = LayerMask.GetMask("Terrain", "Enemy");
        RaycastHit2D hit = Physics2D.Raycast(player.transform.position, player.aimAngle, Mathf.Infinity, mask);

        bool hitEnemy = (hit.collider != null && hit.collider.gameObject.layer == LayerMask.NameToLayer("Enemy"));
        Enemy enemyHit;
        float boost = 0f;

        if (hitEnemy)
        {
            enemyHit = hit.collider.gameObject.GetComponent<Enemy>();
            boost = enemyHit.boostOnHit;
            //enemyHit.TakeDamage(1);
        }

        Vector3 movement = new Vector3(-player.aimAngle.x, -player.aimAngle.y, 0);
        
        movement *= kick + boost;

        player.GetComponent<Rigidbody2D>().AddForce(movement, ForceMode2D.Impulse);


        //bullet line
        Vector3 hitPosition = hit.collider != null ? (Vector3)hit.point : (Vector3)player.aimAngle * 100f;

        GameObject bulletLine = Instantiate(BulletLinePrefab, player.transform.position, Quaternion.identity);
        bulletLine.GetComponent<LineRenderer>().SetPosition(1, hitPosition- player.transform.position);

        //muzzle flash
        Quaternion muzzleFlashRotation = Quaternion.Euler(0, 0, Mathf.Atan2(player.aimAngle.y, player.aimAngle.x) * Mathf.Rad2Deg);


        //instantiate as child of player so it moves with them
        Instantiate(MuzzleFlashPrefab, transform.position, muzzleFlashRotation, player.transform);


        
    }
}




