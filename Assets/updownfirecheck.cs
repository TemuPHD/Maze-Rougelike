using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class updownfirecheck : MonoBehaviour
{
    public static bool set;
    private bool placestart;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(OPENFIREGORDENOPENFIRE.placelock == true)
        {
            if(set == false)
            {
                if(placestart == false)
                {
                    gameObject.transform.position = new Vector3(OPENFIREGORDENOPENFIRE.flameshootx,OPENFIREGORDENOPENFIRE.flameshooty,70.89192f);
                    placestart = true;
                }
                else{
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y+2f,gameObject.transform.position.z);
                gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x+2f,gameObject.transform.localScale.y,gameObject.transform.localScale.z);
                }
                if(gameObject.transform.position.y >= -118.48f)
                {
                    set = true;
                }
            }
        }
        else
        {
            placestart = false;
            set = false;
            gameObject.transform.localScale = new Vector3(2.225f,2.351926f,1);
            gameObject.transform.position = new Vector3(-9999,66,269);
        }
    }
}
