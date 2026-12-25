using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hellgate : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.WelcometoHell == false)
        {
            if(Blind.blindexist == true)
            {
                if(Lockedinready.targetinsight == true)
                {
                    if (KeyII.Key2 == true)
                    {
                        if(thebigone.bossasscrusher == true)
                        {
                            if(Lethalwalls.Fatality == true)
                            {
                                gameObject.transform.position = new Vector3(-997.58f,-996.486629f,-9927);
                            }
                            else
                            {
                                gameObject.transform.position = new Vector3(-2.58f,-4.5f,-19);
                            }
                        }
                        else
                        {
                            gameObject.transform.position = new Vector3(-2.58f,-4.5f,-19);
                        }
                    }
                    else
                    {
                        gameObject.transform.position = new Vector3(-2.58f,-4.5f,-19);
                    }
                }
                else
                {
                    gameObject.transform.position = new Vector3(-2.58f,-4.5f,-19);
                }
            }
            else
            {
                gameObject.transform.position = new Vector3(-2.58f,-4.5f,-19);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-997.58f,-996.486629f,-9927);
        }
    }
}
