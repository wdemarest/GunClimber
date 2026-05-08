using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public TMPro.TextMeshProUGUI AmmoLoadedText;
    public TMPro.TextMeshProUGUI AmmoReserveText;
    public TMPro.TextMeshProUGUI DistanceText;
    public TMPro.TextMeshProUGUI LevelNumText;
    public TMPro.TextMeshProUGUI ScrapText;
    public GameObject DeathText;

    public UnityEngine.UI.Slider HeatBar;
    public UnityEngine.UI.Image HeatBarFill;

    public UnityEngine.UI.Slider HealthBar;

    public WorldGen worldGen;

    public GameObject Body;

    public ParticleSystem SmokeParticles;
    public Light DisrepairLight;
    public Material GunMat;

    public Material EnergizedMat;
    public Material NonEnergizedMat;
    public MeshRenderer BodySphereRenderer;


    public List<GameObject> gunList = new List<GameObject>();
    public int gunEquippedIndex = 0;

    public int GunSlots = 4;

    public float heat = 0f;
    float maxHeat = 3f;

    public Vector2 aimAngle;

    public float health = 10;
    public float maxHealth = 10;

    public float healthDecay = 0.1f;

    public float scrap = 0f;

    public bool energized = false;

    public float exitY = 542f;

    public Gradient heatGradient;
    



    Gun gunEq
    {
        get { return gunList[gunEquippedIndex].GetComponent<Gun>(); }
    }


    List<GameObject> touchingTerrains = new List<GameObject>();


    void Start()
    {
        health = maxHealth;

        UpdateHeatVis();

        if (gunList.Count > 0)
        {
            EquipGun(0);
        }
    }


    void Update()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.x -= Screen.width / 2;
        mousePos.y -= Screen.height / 2;
        aimAngle = new Vector2(mousePos.x, mousePos.y).normalized;


        //adjust camera projection size based on screen aspect ratio
        Camera.main.orthographicSize = gunEq.fov;

        //cool down heat
        float coolRateMultiplier = (touchingTerrains.Count > 0) ? 1f : 0.15f;
        heat -= Time.deltaTime * coolRateMultiplier;
        UpdateHeatVis();

        UpdateAmmoText();

        health -= healthDecay * Time.deltaTime;
        health = Mathf.Min(health, 100);
        HealthBar.value = health / maxHealth;

        //ScrapText.text = scrap.ToString() + " scrap";

        BodySphereRenderer.material = energized ? EnergizedMat : NonEnergizedMat;
        

        if (health <= 0f)
        {
            //die
            Debug.Log("You Died!");

            DeathText.SetActive(true);

            //set death text's child to show distance reached
            DeathText.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = "At " + Mathf.Ceil(transform.position.y) + @"m" + "\nLevel " + (worldGen.levelNum + 1);

            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Player>().enabled = false;
        }

        DistanceText.text = Mathf.Ceil(transform.position.y)+ "m / " + Mathf.Ceil(exitY) + "m";
        LevelNumText.text = "Level " + (worldGen.levelNum + 1);

        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            if (gunEq.loadedAmmo > 0f && gunEq.reloadTimeRemaining <= 0f) //&& heat < 1f)
            {
                Fire();
            }
        }

        if (Input.GetMouseButtonDown(1)) // Right mouse button
        {
            BeginReloads();
        }

        if (Input.GetMouseButtonDown(2))
        {
            TryPickUpGun();
        }

        //mousewheel scroll
        if (Input.mouseScrollDelta.y != 0)
        {
            int scroll = (int)Mathf.Ceil(Input.mouseScrollDelta.y);

            if (scroll != 0)
            {
                EquipGun(Mod(gunEquippedIndex - scroll, gunList.Count));
            }
        }

        if (Input.GetMouseButtonDown(4) || Input.GetMouseButtonDown(3) || Input.GetMouseButtonDown(2) || Input.GetKeyDown(KeyCode.E))
        {
            
            if(energized)
            {
                heat = 0;
                gunEq.reloadTimeRemaining = 0;
                gunEq.loadedAmmo = gunEq.clipSize;

                energized = false;
            }

            /*float cost = 1;

            if (scrap >= cost)
            {
                heat = 0;
                gunEq.reloadTimeRemaining = 0;
                gunEq.loadedAmmo = gunEq.clipSize;

                scrap -= cost;
            }*/
        }

        /*if (Input.GetMouseButtonDown(3) || Input.GetKeyDown(KeyCode.Q))
        {
            if (scrap <= 0 && touchingTerrains.Count > 0)
            {
                health -= 10;

                scrap += 1;
            }
        }*/

        if (transform.position.y >= exitY + 10f)
        {
            health = health/2 + maxHealth/2;

            transform.position = new Vector3(transform.position.x, transform.position.y-520, 0);

            GameObject.Find("GameManager").GetComponent<WorldGen>().CompleteLevel();
        }


        //rotate to face aim direction
        float angle = Mathf.Atan2(aimAngle.y, aimAngle.x) * Mathf.Rad2Deg;
        Body.transform.rotation = Quaternion.Euler(0, 0, angle+90);
        //rotate 90 degrees around current x axis
        Body.transform.Rotate(0, angle+90, 0, Space.Self);

        

        float damagePercent = 1f- health / maxHealth;

        var em = SmokeParticles.emission;
        em.rateOverTime = 1f + damagePercent * 2f;
        em.rateOverDistance = damagePercent * 3f;
        var mainModule = SmokeParticles.main;
        mainModule.startSize = 0.2f + damagePercent * 2.3f;

        DisrepairLight.intensity = (damagePercent - 0.75f) * 4f * 4f;
    }

    void TryPickUpGun()
    {
        //if there's a gun within a meter of me
        GameObject[] gunsFound = GameObject.FindGameObjectsWithTag("Gun");

        for (int i = 0; i < gunsFound.Length; i++)
        {
            GameObject gun = gunsFound[i];
            if (gun.GetComponent<Gun>().isHeld == true) continue;

            float distToGun = (gun.transform.position - transform.position).magnitude;

            if (distToGun < 1.5f)
            {

                if (gunList.Count >= GunSlots)
                {
                    EquipGun(gunEquippedIndex);
                }
                else
                {
                    gunList.Add(gun);
                    EquipGun(gunList.Count - 1);
                }

                gun.GetComponent<Gun>().isHeld = true;
                gun.transform.parent = transform;
                gun.transform.position = new Vector3(0.5f, 0, 0);
            }
        }
    }

    void UpdateHeatVis()
    {
        heat = Mathf.Max(0f, heat);
        heat = Mathf.Min(maxHeat, heat);
        HeatBar.value = heat;

        /*if (heat < 1f)
        {

            HeatBarFill.color = Color.Lerp(lowHeatColor, highHeatColor, heat);

            //GetComponent<SpriteRenderer>().color = Color.Lerp(lowHeatColor, highHeatColor, heat);
            //GetComponent<SpriteRenderer>().color = new Color(0.6f, 0.4f, 1f);

            GunMat.SetColor("_EmissionColor", Color.Lerp(lowHeatColor, highHeatColor, heat));
        }
        else
        {
            HeatBarFill.color = overheatColor;

            //GetComponent<SpriteRenderer>().color = overheatColor;

            GunMat.SetColor("_EmissionColor", overheatColor);
        }*/

        HeatBarFill.color = heatGradient.Evaluate(heat);
        GunMat.SetColor("_EmissionColor", heatGradient.Evaluate(heat));
        
        //set emission color of gun material to be more red based on damage
        
    }

    void Fire()
    {
        gunEq.Fire();
    }

    void BeginReloads()
    {
        //for each gun
        for(int i = 0; i < gunList.Count; i++)
        {
            Gun g = gunList[i].GetComponent<Gun>();
            if (g.reloadTimeRemaining > 0f || g.loadedAmmo >= g.clipSize) continue; //already reloading or full

            g.reloadTimeRemaining = g.reloadDuration;
        }
    }

    void EquipGun(int index)
    {
        if (gunList.Count <= index) return;

        gunEquippedIndex = index;

        //set all other guns inactive
        for (int i = 0; i < gunList.Count; i++)
        {
            //child called Vis
            gunList[i].transform.Find("Vis").gameObject.SetActive(false);
        }

        gunEq.transform.Find("Vis").gameObject.SetActive(true);


        AmmoLoadedText.text = gunEq.loadedAmmo.ToString();
        AmmoReserveText.text = gunEq.ammoReserve.ToString();
    }

    void UpdateAmmoText()
    {
        if (gunEq.reloadTimeRemaining > 0f)
        {
            //update ammo text to show reloading progress
            string reloadingDots = "";
            int dotCount = Mathf.FloorToInt(gunEq.reloadTimeRemaining * 3.5f);
            for (int i = 0; i < dotCount; i++) reloadingDots += ".";
            AmmoLoadedText.text = reloadingDots;
        }
        else
        {
            AmmoLoadedText.text = gunEq.loadedAmmo.ToString();
        }
        AmmoReserveText.text = gunEq.ammoReserve.ToString();
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
    }


    //keep track of all the terrains i'm touching
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            touchingTerrains.Add(collision.gameObject);
        }
    }

    //on trigger enter
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pickup"))
        {
            other.gameObject.GetComponent<Pickup>().OnPickup(this);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Terrain"))
        {
            touchingTerrains.Remove(collision.gameObject);
        }
    }
    
    int Mod(int a, int n) => (a % n + n) % n;

}
