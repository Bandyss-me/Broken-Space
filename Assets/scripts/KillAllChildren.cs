using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillAllChildren : MonoBehaviour
{
    void Start()
    {
        executeEvent();
    }
    
    public void executeEvent()
    {
        Destroy(gameObject);
    }
}
