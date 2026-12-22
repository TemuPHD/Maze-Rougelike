using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class canva40 : MonoBehaviour
{
    public static float canvacolor = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(canva40.canvacolor == 0)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-84f);
        }
        else
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2211.7603f);
        }   
    }
}
