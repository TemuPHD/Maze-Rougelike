using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowplaceT : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.color == 1)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,16.11f,gameObject.transform.position.z);
        }
        if(Player.color == 0)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,9.840001f,gameObject.transform.position.z);
        }
        if(Player.color == 2)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,3.110001f,gameObject.transform.position.z);
        }
        if(Player.color == 3)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-3.889999f,gameObject.transform.position.z);
        }
        if(Player.color == 4)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-9.9f,gameObject.transform.position.z);
        }
    }
}
