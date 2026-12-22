using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class canva7B : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //Into the lake Kris and Noelle went...you know 7B chapter 7B...well the one Deltarune fan who will look through my code will get the ref
    }

    // Update is called once per frame
    void Update()
    {
        if(canva7.canvacolor == 1)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-84f);
        }
        else
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2211.7603f);
        }
    }
}
