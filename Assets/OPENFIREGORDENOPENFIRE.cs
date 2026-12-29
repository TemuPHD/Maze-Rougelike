using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OPENFIREGORDENOPENFIRE : MonoBehaviour
{
    public static bool placelock = false;
    public static float flameshootx;
    public static float flameshooty;
    public Vector3 Randomcell(int width, int height)
   {
      //var r = new Random();
     return new Vector3(-13.79f+(5*Random.Range(0,width)),-121.66f-(5*Random.Range(0,height)),71.03f);
   }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        flameshootx = gameObject.transform.position.x;
        flameshooty = gameObject.transform.position.y;
        if(fireshooter.andBURN == true)
        {
            if(Player.hellshop == false)
            {
                if(placelock == false)
                {
                    gameObject.transform.position = Randomcell(8,6);
                    placelock = true;
                }
            }
            else
            {
              placelock = false;   
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-99,-99999,-66);
            placelock = false;
        }
    }
}
