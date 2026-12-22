using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowplaceM : MonoBehaviour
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
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,15.3f,gameObject.transform.position.z);
        }
        if(Player.color == 0)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,9.030001f,gameObject.transform.position.z);
        }
        if(Player.color == 2)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,2.300001f,gameObject.transform.position.z);
        }
        if(Player.color == 3)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-4.7f,gameObject.transform.position.z);
        }
        if(Player.color == 4)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-10.71f,gameObject.transform.position.z);
        }
    }
}
