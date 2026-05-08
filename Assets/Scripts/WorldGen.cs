using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldGen : MonoBehaviour
{
    public int levelNum = 1;
    
    public float inputSeed = 0f;
    public float seed = 0f;

    public GameObject SquareTerrainPrefab;
    public GameObject BackgroundBlockPrefab;
    public GameObject EnemyPrefab;
    public GameObject VoidSpherePrefab;
    public GameObject RepulseSpherePrefab;
    public GameObject HealPickupPrefab;
    public GameObject ScrapPickupPrefab;


    public GameObject TempDoors;


    public float WorldWidth = 100f;
    public float WorldHeight = 100f;

    /*
    public float TerrainDensity;// = 0.1f; // Number of terrains per unit area
    public float NoiseThreshold;// = 0.8f; // Threshold for terrain placement
    public float NoiseScaleA;// = 10f;
    public float NoiseScaleBX;// = 40f;
    public float NoiseScaleBY;// = 40f;
    */

    public float EnemyNoiseScale = 15f;
    public float EnemyNoiseThreshold = 0.5f;

    public float PickupDensity = 0.0005f;

    float noiseOffset;


    public float TerrainZOffsetMin = 1f;
    public float TerrainZOffsetMax = 4f;
    public float TerrainZScale = 16f;


    public float CoroutineYieldTime = 0.015f;


    //curve
    public AnimationCurve xCurve;
    public AnimationCurve enemiesByAltitude;

    public AnimationCurve EasyRotationCurve;
    public AnimationCurve DefaultRotationCurve;
    public AnimationCurve IceRotationCurve;

    public TextAsset dataJson;

    GenPreset gen;

    void Start()
    {
        GenerateWorld();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            GenerateWorld();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void GenerateWorld()
    {
        TempDoors.SetActive(true);
        
        
        gen = SetUpData().genPresets[levelNum];

        if (gen == null)
        {
            Debug.LogError($"GenPreset of index {levelNum} not found in data.json.");
            return;
        }



        seed = inputSeed != 0 ? inputSeed : Random.Range(0f, 10000f);
        Random.InitState((int)seed);

        noiseOffset = Random.Range(10000f, 100000f);


        StartCoroutine(CleanUpWorld());


        return;

    }


    IEnumerator PlaceAllTheStuff()
    {
        Debug.Log($"Placing all the stuff...");

        float frameTimeLimit = CoroutineYieldTime;
        float frameStartTime = Time.realtimeSinceStartup;
        

        float worldArea = WorldWidth * WorldHeight;


        int terrainToPlace = Mathf.RoundToInt(worldArea * gen.TerrainDensity);
        for (int i = 0; i < terrainToPlace; i++)
        {
            PlaceTerrain();
            
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }

        
        for (int i = 0; i < 1000; i++)
        {
            PlaceBgBlock();
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }


        int enemiesToPlace = Mathf.RoundToInt(worldArea * gen.BoostDensity);

        for (int i = 0; i < enemiesToPlace; i++)
        {
            PlaceEnemy("boost");
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }

        
        if(gen.PlaceVoidSpheres){
            for (int i = 0; i < 30; i++)
            {
                PlaceEnemy("voidSphere");
                if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
                {
                    yield return null;
                    frameStartTime = Time.realtimeSinceStartup;
                }
            }
        }

        int pickupsToPlace = Mathf.RoundToInt(worldArea * PickupDensity);

        for (int i = 0; i < pickupsToPlace; i++)
        {
            string type = "scrap";

            PlacePickup(type);
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }

        Debug.Log($"Finished placing all the stuff.");
        TempDoors.SetActive(false);
    }

    IEnumerator CleanUpWorld()
    {
        float frameTimeLimit = CoroutineYieldTime;
        float frameStartTime = Time.realtimeSinceStartup;
        
        //destroy all terrains
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Terrain"))
        {
            Destroy(obj);
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }

        //destroy all enemies
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(obj);
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }

        //destroy all pickups
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Pickup"))
        {
            Destroy(obj);
            if (Time.realtimeSinceStartup - frameStartTime > frameTimeLimit)
            {
                yield return null;
                frameStartTime = Time.realtimeSinceStartup;
            }
        }


        StartCoroutine(PlaceAllTheStuff());
    }



    public void CompleteLevel()
    {
        levelNum++;

        GenerateWorld();
    }


    Data SetUpData()
    {
        // Check if persistent data.json exists, if not, create it from embedded asset
        string filename = "data.json";
        string dataPath = System.IO.Path.Combine(Application.dataPath, filename);

        //Debug.Log($"Looking for data.json at: {Application.dataPath}");

        if (!System.IO.File.Exists(dataPath))
        {
            System.IO.File.WriteAllText(dataPath, dataJson.text);
            //Debug.Log($"Created persistent data.json at: {dataPath}");
        }

        string dataString = System.IO.File.ReadAllText(dataPath);

        return JsonUtility.FromJson<Data>(dataString);
    }


    void PlaceTerrain()
    {
        bool positionFound = false;
        Vector3 position = Vector3.zero;

        for (int attempts = 0; attempts < 100 && !positionFound; attempts++)
        {
            position.x = Random.Range(-WorldWidth / 2, WorldWidth / 2);
            float GapAboveFloor = gen.TerSizeMax * 0.7071f + 2f; //multiplying by half of root(2) to get the distance from the center to the corner
            position.y = Random.Range(GapAboveFloor, WorldHeight);


            //random noise threshold
            //float NoiseThreshold = Random.Range(0.3f, 0.7f);

            if (GetPerlin(position.x, position.y) > gen.NoiseThreshold)
            {
                positionFound = true;
                break;
            }
        }

        position.z = TerrainZScale / 2f - Random.Range(TerrainZOffsetMin, TerrainZOffsetMax);
        //position.z = TerrainZScale / 2f - (1 + (GetPerlinWithXYScales(position.x, position.y, gen.NoiseScaleBX, gen.NoiseScaleBY) * 3));

        AnimationCurve rotCurve = gen.RotCurve == "icy" ? IceRotationCurve : gen.RotCurve =="easy" ? EasyRotationCurve : DefaultRotationCurve;

        float rot = rotCurve.Evaluate(Random.value) * 45;
        if (Random.value > 0.5f) rot *= -1;

        if (position.y > WorldHeight - 15) rot /= 3;

        //rotate 90 degrees 0 to 3 times
        //rot += 90 * Mathf.Floor(Random.value * 4);

        //50% chance to flip vertically
        if (Random.value > 0.5f) rot += 180;

        Quaternion rotation = Quaternion.Euler(0, 0, rot);


        GameObject terrainObject = Instantiate(SquareTerrainPrefab, position, rotation);

        float scale = gen.TerSizeMin + ((gen.TerSizeMax - gen.TerSizeMin) * Random.value); //PieceSizeCurve.Evaluate(Random.value);

        terrainObject.transform.localScale = new Vector3(scale, scale, TerrainZScale);
    }

    void PlaceBgBlock()
    {
        Vector3 position = Vector3.zero;
            
        position.x = Random.Range(-WorldWidth / 2, WorldWidth / 2);
        position.y = Random.Range(-30, WorldHeight+30);

        position.z = 36f - Random.value * -16f;


        //random rotation
        Quaternion rotation = Quaternion.Euler(0, 0, Random.value * 360);


        GameObject terrainObject = Instantiate(BackgroundBlockPrefab, position, rotation);

        float scale = Random.Range(32f, 64f); //PieceSizeCurve.Evaluate(Random.value);

        terrainObject.transform.localScale = new Vector3(scale, scale, 16);
    }

    void PlaceEnemy(string type = "boost")
    {
        bool positionFound = false;
        Vector2 position = Vector3.zero;

        for (int attempts = 0; attempts < 100 && !positionFound; attempts++)
        {
            position.x = Random.Range(-WorldWidth / 2, WorldWidth / 2);
            position.y = Random.Range(0, WorldHeight);

            //random noise threshold
            //float NoiseThreshold = Random.Range(0.3f, 0.7f);

            if (GetEnemyPerlin(position.x, position.y) > EnemyNoiseThreshold || type == "voidSphere")
            {
                positionFound = true;
                break;
            }
        }

        if( type == "boost")
            Instantiate(EnemyPrefab, position, Quaternion.identity);
        else if( type == "voidSphere"){
            GameObject prefab = (Random.value > 0.5f) ? RepulseSpherePrefab : VoidSpherePrefab;
            Instantiate(prefab, position, Quaternion.identity);
        }

    }

    void PlacePickup(string type)
    {
        bool positionFound = false;
        Vector2 position = Vector3.zero;

        for (int attempts = 0; attempts < 100 && !positionFound; attempts++)
        {
            position.x = Random.Range(-WorldWidth / 2, WorldWidth / 2);
            position.y = Random.Range(0, WorldHeight);

            positionFound = true;
        }

        if (type == "heal")
        {
            Instantiate(HealPickupPrefab, position, Quaternion.identity);
        }
        else
        {
            Instantiate(ScrapPickupPrefab, position, Quaternion.identity);
        }

    }

    float GetPerlin(float x, float y)
    {
        //Debug.Log("Perlin A: " + GetPerlinValue(x, y, NoiseScaleA) + " Perlin B: " + GetPerlinValue(x, y, NoiseScaleB));
        //Debug.Log("Average: " + (GetPerlinValue(x, y, NoiseScaleA) + GetPerlinValue(x, y, NoiseScaleB)) / 2f);

        return (GetPerlinValue(x, y, gen.NoiseScaleA) + GetPerlinWithXYScales(x, y, gen.NoiseScaleBX, gen.NoiseScaleBY)) / 2f;
    }

    float GetEnemyPerlin(float x, float y)
    {
        float altitudeModifier = enemiesByAltitude.Evaluate(y / WorldHeight);

        x += noiseOffset * 2;
        y += noiseOffset * 2;

        x /= EnemyNoiseScale;
        y /= EnemyNoiseScale;

        //Debug.Log("altitudeModifier " + altitudeModifier);
        //Debug.Log("val " + (GetPerlinValue(x, y, EnemyNoiseScale) + altitudeModifier));

        return GetPerlinValue(x, y, EnemyNoiseScale) + altitudeModifier;
    }

    float GetPerlinValue(float x, float y, float scale = 1f)
    {
        return GetPerlinWithXYScales(x, y, scale, scale);
    }

    float GetPerlinWithXYScales(float x, float y, float scaleX = 1f, float scaleY = 1f)
    {
        //float closenessToRightEdge = x / WorldWidth + 0.5f;
        //float mountainousnessFactor = xCurve.Evaluate(closenessToRightEdge);

        x += noiseOffset;
        y += noiseOffset;

        x /= scaleX;
        y /= scaleY;


        return Mathf.PerlinNoise(x, y); //+ mountainousnessFactor;
    }

    // Tries to load an external, editable data.json from several common locations.
    // Order: Application.persistentDataPath, exe folder (one level up from dataPath), StreamingAssets, current working directory.
    // If none found, falls back to the embedded TextAsset `dataJson`. On first run it will copy the embedded JSON to persistentDataPath
    // so a friend receiving a build can edit that file.

    /*
    Data LoadDataFromExternalOrEmbedded()
    {
        string filename = "data.json";
        string persistentPath = Path.Combine(Application.persistentDataPath, filename);

        // 1) persistentDataPath
        if (File.Exists(persistentPath))
        {
            string text = File.ReadAllText(persistentPath);
            Debug.Log($"Loaded data.json from persistentDataPath: {persistentPath}");
            //data = JsonUtility.FromJson<Data>(text);
        }
    }*/
}