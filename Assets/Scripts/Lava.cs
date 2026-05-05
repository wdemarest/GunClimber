using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lava : MonoBehaviour
{
    public float riseSpeed = 1f;

    void Update()
    {
        transform.position += new Vector3(0, riseSpeed * Time.deltaTime, 0);

        if (Input.GetKeyDown(KeyCode.Alpha1)) riseSpeed = 1;
        if (Input.GetKeyDown(KeyCode.Alpha2)) riseSpeed = 2;
        if (Input.GetKeyDown(KeyCode.Alpha3)) riseSpeed = 3;
        if (Input.GetKeyDown(KeyCode.Alpha4)) riseSpeed = 4;
        if (Input.GetKeyDown(KeyCode.Alpha5)) riseSpeed = 5;
        if (Input.GetKeyDown(KeyCode.Alpha6)) riseSpeed = 6;
        if (Input.GetKeyDown(KeyCode.Alpha7)) riseSpeed = 7;
        if (Input.GetKeyDown(KeyCode.Alpha8)) riseSpeed = 8;
        if (Input.GetKeyDown(KeyCode.Alpha9)) riseSpeed = 9;
        if (Input.GetKeyDown(KeyCode.Alpha0)) riseSpeed = 0;
    }
}
