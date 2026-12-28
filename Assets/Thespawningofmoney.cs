using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Thespawningofmoney : MonoBehaviour
{
    public static bool chaching = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
private void OnCollisionEnter(Collision collision)
    {
      if (collision.gameObject.CompareTag("Player"))
        {
            chaching = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
                if(Player.hellwins == 2)
        {
            gameObject.transform.position = new Vector3(0,-133.15f,-18.63808f);
        }
        else
        {
            gameObject.transform.position = new Vector3(990,-1933.15f,-198.63808f);
        }
    }
}
