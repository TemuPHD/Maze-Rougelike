using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fireshooter : MonoBehaviour
{
    public static bool andBURN = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
private void OnCollisionEnter(Collision collision)
    {
      if (collision.gameObject.CompareTag("Player"))
        {
            andBURN = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(andBURN == false){
            if(FireTileAdd.hellchoice1 == 2)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
            }
            else
            {
                if(FireTileAdd.hellchoice2 == 2)
                {
                    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
                }
                else
                {
                    if(FireTileAdd.hellchoice3 == 2)
                    {
                        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
                    }
                    else
                    {
                        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-9918.63808f);
                    }
                }
            }
            }
    }
}
