using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireman : MonoBehaviour
{
    public GameObject Spawner;
    // Start is called before the first frame update
    void Start()
    {
        Spawner = GameObject.FindWithTag("Boss");
        Spawner.transform.parent = transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
