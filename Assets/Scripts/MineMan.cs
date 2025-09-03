using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MineMan : MonoBehaviour
{
    public GameObject Spawner;

    [SerializeField]
    float range = 0.5f;
    [SerializeField]
    float maxDistance = 6f;

    Vector2 Waypoint;

    public BasicBoss boss;

    public float newminecount = 0;

    public GameObject mine;



    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        Spawner = GameObject.FindWithTag("Boss");
        boss = Spawner.GetComponent<BasicBoss>();
        Spawner.transform.parent = transform;
        Waypoint = transform.position;
        SetNewDestination();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, Waypoint, boss.movespeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, Waypoint) < range )
        {
            SetNewDestination();
        }
        newminecount -= Time.deltaTime;
        if(newminecount < 0)
        {
            newminecount = boss.attackspeed;
            Instantiate(mine, transform.position,transform.rotation);
        }
    }

    private void SetNewDestination()
    {
        Waypoint = new Vector2(Random.Range(-maxDistance,maxDistance), Random.Range(-maxDistance,maxDistance));
    }


}
