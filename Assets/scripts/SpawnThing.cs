using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnThing : MonoBehaviour
{
    public float time = 60f;
    private float m_timeUsed = 0f;

    void Update()
    {
        m_timeUsed += Time.deltaTime;

        if (m_timeUsed >= time)
        {
            transform.localPosition = GameObject.Find("Spawn").transform.localPosition;
        }
    }
}
