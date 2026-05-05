using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EdgeWorldGen : MonoBehaviour
{
    public float WorldWidth = 100f;
    public float WorldHeight = 100f;

    public float NoiseThreshold = 0.8f; // Threshold for terrain placement
    public float NoiseScaleA = 1f; // Scale of the Perlin noise
    public float NoiseScaleB = 10f; // Scale of the Perlin noise

    //create dictionary to hold terrain
    public Dictionary<Vector2, TerrainNode> terrainDict = new Dictionary<Vector2, TerrainNode>();

    public GameObject TerrainNodePrefab;
    public GameObject TerrainPolygonPrefab;

    void Start()
    {
        GenerateWorld();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GenerateWorld();
        }
    }


    void GenerateWorld()
    {
        Debug.Log("Generating edgy world...");

        //destroy all terrains
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Terrain"))
        {
            Destroy(obj);
        }

        //init terrainDict and set noisy
        for (float x = -WorldWidth / 2; x < WorldWidth / 2; x += 1f)
        {
            for (float y = 0; y < WorldHeight; y += 1f)
            {
                if (!terrainDict.ContainsKey(new Vector2(x, y)))
                        terrainDict[new Vector2(x, y)] = new TerrainNode();
                if (GetPerlin(x, y) > NoiseThreshold)
                {
                    terrainDict[new Vector2(x, y)].noisy = true;
                }
            }
        }

        //neighbor offsets in clockwise order starting from bottom-left
        Vector2[] neighborOffsets = new Vector2[]
        {
            new Vector2(-1, -1),
            new Vector2(-1, 0),
            new Vector2(-1, 1),
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(1, 0),
            new Vector2(1, -1),
            new Vector2(0, -1)
        };

        //set edge
        for (float x = -WorldWidth / 2; x < WorldWidth / 2; x += 1f)
        {
            for (float y = 0; y < WorldHeight; y += 1f)
            {
                //make array of 8 neighbors
                bool[] neighbors = new bool[8];

                foreach (Vector2 offset in neighborOffsets)
                {
                    Vector2 neighborPos = new Vector2(x, y) + offset;
                    if (terrainDict.ContainsKey(neighborPos) && terrainDict[neighborPos].noisy)
                    {
                        neighbors[System.Array.IndexOf(neighborOffsets, offset)] = true;
                    }
                }

                //if no orthagonal neighbors are false, continue. because not exposed to air
                if (neighbors[1] && neighbors[3] && neighbors[5] && neighbors[7]) continue;

                //set edge
                for (int i = 0; i < neighbors.Length; i++)
                {
                    if (neighbors[i] && (neighbors[(i + 1) % neighbors.Length] || neighbors[(i + neighbors.Length + 2) % neighbors.Length]))
                    {
                        terrainDict[new Vector2(x, y)].edge = true;
                        break;
                    }
                }
            }
        }

        //create polygons
        for (float x = -WorldWidth / 2; x < WorldWidth / 2; x += 1f)
        {
            for (float y = 0; y < WorldHeight; y += 1f)
            {
                Vector2 scanPosition = new Vector2(x, y);
                if (terrainDict.ContainsKey(scanPosition) && terrainDict[scanPosition].edge && !terrainDict[scanPosition].used)
                {
                    //start polygon
                    List<Vector2> polygon = new List<Vector2>();
                    Vector2 currentPos = scanPosition;
                    int currentDir = 0; //start facing bottom-left

                    bool polygonComplete = false;

                    //for 1000 iterations or until back at start
                    for (int iter = 0; iter < 1000; iter++)
                    {

                        //mark current as used and add to polygon
                        terrainDict[currentPos].used = true;
                        polygon.Add(currentPos);

                        //check neighbors in clockwise order starting from currentDir - 3
                        for (int i = 0; i < neighborOffsets.Length; i++)
                        {
                            currentDir++;
                            Vector2 offset = neighborOffsets[currentDir % neighborOffsets.Length];
                            Vector2 neighborPos = currentPos + offset;
                            if (terrainDict.ContainsKey(neighborPos) && terrainDict[neighborPos].edge)
                            {
                                if (neighborPos == scanPosition)
                                {
                                    polygonComplete = true;
                                    break;
                                }

                                if (terrainDict[neighborPos].used)
                                {
                                    Debug.LogException(new System.Exception("TRIED TO PUT USED NODE INTO POLYGON"));

                                }

                                currentPos = neighborPos;
                                break;
                            }


                            /*
                            terrainDict[currentPos].used = true;
                            polygon.Add(currentPos);

                            //check neighbors in clockwise order starting from currentDir - 1
                            bool foundNext = false;
                            for (int i = 0; i < neighborOffsets.Length; i++)
                            {
                                int checkDir = (currentDir + i + neighborOffsets.Length - 1) % neighborOffsets.Length;
                                Vector2 neighborPos = currentPos + neighborOffsets[checkDir];
                                if (terrainDict.ContainsKey(neighborPos) && terrainDict[neighborPos].edge)
                                {
                                    currentPos = neighborPos;
                                    currentDir = checkDir;
                                    foundNext = true;
                                    break;
                                }
                            }

                            if (!foundNext) break; //no next edge found, end polygon

                            if (currentPos == scanPosition) break; //back at start, end polygon
                            */
                        }

                        if (polygonComplete) break;
                    }

                    //create closed sprite shape from polygon points
                        GameObject polygonObj = Instantiate(TerrainPolygonPrefab, Vector3.zero, Quaternion.identity);

                    //set points of polygon collider
                    PolygonCollider2D polyCollider = polygonObj.GetComponent<PolygonCollider2D>();
                    polyCollider.SetPath(0, polygon.ConvertAll(p => p - (Vector2)polygonObj.transform.position).ToArray());

                    //log polyCollider points
                    Debug.Log("Created polygon with " + polygon.Count + " points.");

                    /*
                    GameObject polygonObj = new GameObject("Polygon");
                    polygonObj.tag = "Terrain";
                    polygonObj.transform.position = Vector3.zero;
                    polygonObj.AddComponent<SpriteRenderer>();
                    polygonObj.AddComponent<PolygonCollider2D>();
                    SpriteShapeController shape = polygonObj.AddComponent<SpriteShapeController>();
                    shape.spline.Clear();
                    foreach (Vector2 point in polygon)
                    {
                        shape.spline.InsertPointAt(shape.spline.GetPointCount(), new Vector3(point.x, point.y, 0f));
                    }
                    shape.spline.isOpenEnded = false;
                    shape.spline.SetHeight(0, 1f);
                    shape.RefreshSpriteShape();
                    polygonObj.GetComponent<SpriteRenderer>().color = Color.green;
                    polygonObj.GetComponent<PolygonCollider2D>().points = polygon.ConvertAll(p => p - (Vector2)polygonObj.transform.position).ToArray();
                    */



                }


            }
        }

        //temp render
        foreach (KeyValuePair<Vector2, TerrainNode> entry in terrainDict)
        {
            Vector2 position = entry.Key;
            TerrainNode node = entry.Value;

            if (node.noisy)
            {
                GameObject terrainNode = Instantiate(TerrainNodePrefab, new Vector3(position.x, position.y, 0f), Quaternion.identity);

                if (node.edge)
                {
                    terrainNode.GetComponent<SpriteRenderer>().color = Color.red;
                }
            }
        }

        
    }

    /*
    void MakeNode(float x, float y)
    {
        Vector2 position = new Vector2(x, y);
        if (!terrainDict.ContainsKey(position))
        {
            GameObject node = Instantiate(TerrainNodePrefab, new Vector3(position.x, position.y, 0f), Quaternion.identity);
            terrainDict[position] = node;
            
            //if (terrainDict.ContainsKey(new Vector2(position.x, position.y))) Debug.Log("Placed node at " + position);
        }
    }

    void SetNodeConnections(float x, float y)
    {
        Vector2 position = new Vector2(x, y);
        if (!terrainDict.ContainsKey(position)) return;


        Vector2[] neighborOffsets = new Vector2[]
        {
            new Vector2(-1, -1),
            new Vector2(-1, 0),
            new Vector2(-1, 1),
            new Vector2(0, -1)
        };

        foreach(Vector2 offset in neighborOffsets)
        {
            Vector2 neighborPos = position + offset;
            if (terrainDict.ContainsKey(neighborPos))
            {
                Debug.Log("Connecting node at " + position + " to neighbor at " + neighborPos);
                
                GameObject node = terrainDict[position];

                //add line child object
                GameObject line = Instantiate(TerrainLinePrefab, node.transform.position, Quaternion.identity);
                line.transform.parent = node.transform;

                //add edge collider component between the two nodes
                EdgeCollider2D edge = line.GetComponent<EdgeCollider2D>();
                edge.points = new Vector2[] { Vector2.zero, offset };

                //add line renderer component between the two nodes
                LineRenderer lineRenderer = line.GetComponent<LineRenderer>();
                lineRenderer.SetPosition(0, Vector3.zero);
                lineRenderer.SetPosition(1, new Vector3(offset.x, offset.y, 0f));
                lineRenderer.startColor = Color.green;
            }
        }
    }
    */


    float GetPerlin(float x, float y)
    {
        //Debug.Log("Perlin A: " + GetPerlinValue(x, y, NoiseScaleA) + " Perlin B: " + GetPerlinValue(x, y, NoiseScaleB));
        //Debug.Log("Average: " + (GetPerlinValue(x, y, NoiseScaleA) + GetPerlinValue(x, y, NoiseScaleB)) / 2f);

        return (GetPerlinValue(x, y, NoiseScaleA) + GetPerlinValue(x, y, NoiseScaleB)) / 2f;
    }

    float GetPerlinValue(float x, float y, float scale = 1f)
    {
        x += 10000f;
        y += 10000f;

        x /= scale;
        y /= scale;

        return Mathf.PerlinNoise(x, y);
    }
}
