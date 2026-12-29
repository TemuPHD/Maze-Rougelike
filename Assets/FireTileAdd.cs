using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireTileAdd : MonoBehaviour
{
    private bool hellchoicelock;
    public static float hellchoice1;
    public static float hellchoice2;
    public static float hellchoice3;
    public static bool flametiles;
    // Start is called before the first frame update
    void Start()
    {
        
    }
private void OnCollisionEnter(Collision collision)
    {
      if (collision.gameObject.CompareTag("Player"))
        {
            flametiles = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Player.hellwins >= 3)
        {
            if(Player.hellshop == true){
            if(hellchoicelock == false)
            {
                hellchoice1 = Random.Range(1,6);
                hellchoice2 = Random.Range(1,6);
                if(hellchoice2 == hellchoice1)
                {
                    hellchoice2 = Random.Range(1,6);
                }
                else
                {
                    hellchoice3 = Random.Range(1,6);
                    if(hellchoice3 == hellchoice1)
                    {
                        hellchoice3 = Random.Range(1,6);
                    }
                    else
                    {
                        if(hellchoice3 == hellchoice2)
                        {
                            hellchoice3 = Random.Range(1,6);
                        }
                        else
                        {
                            hellchoicelock = true;
                        }
                    }
                }
            }
            }
            else
            {
                hellchoicelock = false;
            }
            if(flametiles == false){
            if(hellchoice1 == 1)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
            }
            else
            {
                if(hellchoice2 == 1)
                {
                    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-18.63808f);
                }
                else
                {
                    if(hellchoice3 == 1)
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
            else
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-66);
            }
        }
        else
        {
            hellchoice1 = 0;
            hellchoice2 = 0;
            hellchoice3 = 0;
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-66);
        }
    }
}
