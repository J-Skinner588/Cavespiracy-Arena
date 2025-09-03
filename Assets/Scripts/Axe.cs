using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Axe : MonoBehaviour
{
    public GameObject player;

    viking viking;

    public Transform targetposition;

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        targetposition = player.transform;
        transform.position = Vector2.MoveTowards(transform.position, targetposition.position, viking.axespeed * Time.deltaTime);
    }

    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetposition.position, viking.axespeed * Time.deltaTime);
        transform.Rotate(new Vector3(0, 0, 100) * Time.deltaTime);

        if (transform.position == player.transform.position)
            Destroy(this);
    }
}
