using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class canva22B : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //mega depths side B
    }

    // Update is called once per frame
    void Update()
    {
        if(canva22.canvacolor == 1)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-84f);
        }
        else
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2211.7603f);
        } 
    }
}
