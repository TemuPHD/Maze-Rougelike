using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Visiontrack : MonoBehaviour
{
    public static float camlock = 0;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(0,1,-14);
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.INferno == true)
        {
            if(helltimer.wompwomp == true)
            {
                gameObject.transform.position = new Vector3(1.4f,-134f,-106.2f);
            }
            else{
            if(Player.swordtutorial == true)
            {
                gameObject.transform.position = new Vector3(389.9f,-242.1f,-45);
            }
            else
            {
                if(Player.hellshop == true)
                    {
                        gameObject.transform.position = new Vector3(6,-134,-41.8f);
                    }
                else
                {
                    gameObject.transform.position = new Vector3(6,-134,41);
                }
            }
            }
        }
        else{
        if(Player.goingdown == true)
        {
            gameObject.transform.position = new Vector3(0,Player.PlaYer,-34);
            Visiontrack.camlock = 0;
        }
        else{
        if(konamicheck.kunami == true)
        {
            gameObject.transform.position = new Vector3(0,1,-126f);
        }
        else{
        if(Player.inshop == true)
        {
            if(Visiontrack.camlock == 0)
            {
                gameObject.transform.position = new Vector3(0,1,-34);
                Visiontrack.camlock = 1;
            }
        }
       if(Player.inshop == false)
        {
            if(Visiontrack.camlock == 1)
            {
                gameObject.transform.position = new Vector3(0,1,-14);
                Visiontrack.camlock = 0;
            }
        }
        if(Visiontrack.camlock == 2)
                {
                    gameObject.transform.position = new Vector3(0,1,-59);
                }
        }
    }
        }
    }
}
