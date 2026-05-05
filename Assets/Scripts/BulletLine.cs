using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletLine : MonoBehaviour
{
    public float maxLifeTime = 1f;
    float lifeTime;

    void Start()
    {
        lifeTime = maxLifeTime;
    }

    // Update is called once per frame
    void Update()
    {
        lifeTime -= Time.deltaTime;

        LineRenderer lr = GetComponent<LineRenderer>();

        lr.startColor = new Color(lr.startColor.r, lr.startColor.g, lr.startColor.b, (lifeTime / maxLifeTime) / 2f);
        if (lifeTime <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
