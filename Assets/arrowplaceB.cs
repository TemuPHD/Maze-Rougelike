using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowplaceB : MonoBehaviour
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
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,14.36f,gameObject.transform.position.z);
        }
        if(Player.color == 0)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,8.09f,gameObject.transform.position.z);
        }
        if(Player.color == 2)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,1.36f,gameObject.transform.position.z);
        }
        if(Player.color == 3)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-5.64f,gameObject.transform.position.z);
        }
        if(Player.color == 4)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,-11.65f,gameObject.transform.position.z);
        }
    }
}
