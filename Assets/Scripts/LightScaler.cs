using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightScale : MonoBehaviour
{
    public GameObject scaleSource;


    
    void Start()
    {
        GetComponent<Light>().range *= scaleSource.transform.localScale.x  / 2f + 3f;
        //GetComponent<Light>().intensity *= scaleSource.transform.localScale.x / 2f + 3f;
    }
}
